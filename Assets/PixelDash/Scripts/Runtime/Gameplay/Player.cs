using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// The runner: always moves right, jumps on the one button (higher while held), hops over
    /// one-tile steps by itself, and respawns a little way back after falling into a pit.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class Player : MonoBehaviour
    {
        private enum State
        {
            Waiting,
            Running,
            Cleared,
            Dead,
        }

        private const float FallLimit = -3f;
        private const float FrameTime = 0.1f;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private readonly List<Vector2> _safePositions = new List<Vector2>();

        private Rigidbody2D _body;
        private BoxCollider2D _collider;
        private SpriteRenderer _renderer;
        private Sprite[] _frames;
        private IGameEvents _events;
        private ContactFilter2D _solidFilter;

        private State _state;
        private bool _grounded;
        private bool _jumping;
        private bool _held;
        private float _coyote;
        private float _jumpBuffer;
        private float _invincible;
        private float _pause;
        private float _animationTime;

        public int Health { get; private set; }

        public bool IsAlive => _state != State.Dead;

        public bool IsFalling => _body.linearVelocity.y < 0.5f;

        /// <summary>The y of the player's feet.</summary>
        public float Bottom => _collider.bounds.min.y;

        public void Init(Sprite[] frames, IGameEvents events)
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<BoxCollider2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _frames = frames;
            _events = events;

            _body.gravityScale = PlayerTuning.Gravity / -Physics2D.gravity.y;
            _body.freezeRotation = true;
            _body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _body.sharedMaterial = new PhysicsMaterial2D("Player") { friction = 0f, bounciness = 0f };

            _collider.size = new Vector2(0.6f, 0.95f);
            _collider.offset = new Vector2(0f, 0.55f);
            _collider.edgeRadius = 0.05f;

            _solidFilter = new ContactFilter2D { useTriggers = false };
            _solidFilter.useLayerMask = false;

            _renderer.sprite = frames[0];
            _renderer.sortingOrder = 10;
            Health = PlayerTuning.MaxHealth;
            _state = State.Waiting;
        }

        /// <summary>Starts running.</summary>
        public void Begin()
        {
            if (_state == State.Waiting)
                _state = State.Running;
        }

        public void Bounce()
        {
            var velocity = _body.linearVelocity;
            velocity.y = _held ? PlayerTuning.StompBounceHeldVelocity : PlayerTuning.StompBounceVelocity;
            _body.linearVelocity = velocity;
            _jumping = _held;
        }

        public void Hurt()
        {
            if (_invincible > 0f || _state != State.Running)
                return;

            Health--;
            _events.PlayerHurt(Health);

            if (Health <= 0)
            {
                Die();
                return;
            }

            _invincible = PlayerTuning.InvincibleTime;
            var velocity = _body.linearVelocity;
            velocity.y = PlayerTuning.HurtHopVelocity;
            _body.linearVelocity = velocity;
            _jumping = false;
        }

        public bool Heal()
        {
            if (Health >= PlayerTuning.MaxHealth || !IsAlive)
                return false;

            Health++;
            _events.HeartCollected(Health);
            return true;
        }

        public void ReachGoal()
        {
            if (_state != State.Running)
                return;

            _state = State.Cleared;
            _invincible = 0f;
            _renderer.enabled = true;
            _events.GoalReached();
        }

        private void Update()
        {
            if (_state == State.Running)
            {
                if (GameInput.Pressed)
                    _jumpBuffer = PlayerTuning.JumpBufferTime;
                _held = GameInput.Held;
            }

            Animate();
        }

        private void FixedUpdate()
        {
            if (_state == State.Dead)
                return;

            var dt = Time.fixedDeltaTime;
            _jumpBuffer -= dt;
            _invincible -= dt;
            _pause -= dt;

            var velocity = _body.linearVelocity;
            _grounded = velocity.y <= 0.01f && Cast(Vector2.down, 0.06f, hit => hit.normal.y > 0.5f);

            if (_grounded)
            {
                _coyote = PlayerTuning.CoyoteTime;
                _jumping = false;
                RememberSafePosition();
            }
            else
            {
                _coyote -= dt;
            }

            switch (_state)
            {
                case State.Running:
                    velocity.x = _pause > 0f ? 0f : PlayerTuning.RunSpeed;
                    break;
                case State.Cleared:
                    velocity.x = Mathf.MoveTowards(velocity.x, 0f, 20f * dt);
                    break;
                default:
                    velocity.x = 0f;
                    break;
            }

            if (_state == State.Running && _pause <= 0f)
            {
                if (_jumpBuffer > 0f && _coyote > 0f)
                {
                    velocity.y = PlayerTuning.JumpVelocity;
                    _jumpBuffer = 0f;
                    _coyote = 0f;
                    _jumping = true;
                    _events.Jumped();
                }
                else if (_grounded && IsLowStepAhead())
                {
                    velocity.y = PlayerTuning.VaultVelocity;
                    _coyote = 0f;
                }
            }

            if (_jumping && !_held && velocity.y > 0f)
            {
                velocity.y *= PlayerTuning.JumpCutMultiplier;
                _jumping = false;
            }

            velocity.y = Mathf.Max(velocity.y, -PlayerTuning.MaxFallSpeed);
            _body.linearVelocity = velocity;

            if (_body.position.y < FallLimit)
                FellIntoPit();
        }

        private void Animate()
        {
            if (_state == State.Running && _grounded && _pause <= 0f)
                _animationTime += Time.deltaTime;

            var frame = _grounded ? (int)(_animationTime / FrameTime) % _frames.Length : _frames.Length - 1;
            _renderer.sprite = _frames[frame];

            // Blink while invincible.
            _renderer.enabled = _invincible <= 0f || (int)(_invincible * 12f) % 2 == 0;
        }

        private bool IsLowStepAhead()
        {
            if (!Cast(Vector2.right, 0.06f, hit => hit.normal.x < -0.5f))
                return false;

            // Something is directly ahead; it is a low step if nothing is in the way one tile higher.
            var bounds = _collider.bounds;
            var origin = new Vector2(bounds.max.x + 0.02f, bounds.min.y + 1.05f);
            return Physics2D.Raycast(origin, Vector2.right, _solidFilter, _hits, 0.3f) == 0;
        }

        private bool Cast(Vector2 direction, float distance, System.Predicate<RaycastHit2D> accept)
        {
            var count = _body.Cast(direction, _solidFilter, _hits, distance);
            for (var i = 0; i < count; i++)
            {
                if (accept(_hits[i]))
                    return true;
            }

            return false;
        }

        private void RememberSafePosition()
        {
            var position = _body.position;
            if (_safePositions.Count > 0 && position.x < _safePositions[_safePositions.Count - 1].x + 0.5f)
                return;

            _safePositions.Add(position);
            if (_safePositions.Count > 64)
                _safePositions.RemoveAt(0);
        }

        private void FellIntoPit()
        {
            var fallX = _body.position.x;
            Health--;
            _events.PlayerHurt(Health);

            if (Health <= 0)
            {
                Die();
                return;
            }

            // Go back to solid ground a couple of tiles before the pit.
            var respawn = _safePositions.Count > 0 ? _safePositions[0] : (Vector2)transform.position;
            for (var i = _safePositions.Count - 1; i >= 0; i--)
            {
                if (_safePositions[i].x < fallX - 3f)
                {
                    respawn = _safePositions[i];
                    break;
                }
            }

            _body.position = respawn + Vector2.up * 0.1f;
            transform.position = _body.position;
            _body.linearVelocity = Vector2.zero;
            _pause = PlayerTuning.RespawnPauseTime;
            _invincible = PlayerTuning.InvincibleTime;
            _jumping = false;
            _jumpBuffer = 0f;
        }

        private void Die()
        {
            _state = State.Dead;
            _renderer.enabled = true;
            StartCoroutine(DeathAnimation());
        }

        private IEnumerator DeathAnimation()
        {
            _collider.enabled = false;
            _renderer.flipY = true;
            _renderer.sortingOrder = 100;
            _body.linearVelocity = new Vector2(0f, 12f);

            yield return new WaitForSeconds(1.4f);

            _body.simulated = false;
            _events.PlayerDied();
        }
    }
}
