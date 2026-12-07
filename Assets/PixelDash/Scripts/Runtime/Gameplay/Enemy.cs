using System.Collections;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// Something that hurts the player on contact but can be defeated by landing on it from above.
    /// Enemies stay still until the camera is about to show them.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
    public abstract class Enemy : MonoBehaviour
    {
        private const float ActivationMargin = 2f;

        private Collider2D _collider;
        private bool _dead;

        protected Rigidbody2D Body { get; private set; }

        protected SpriteRenderer Renderer { get; private set; }

        protected IGameEvents Events { get; private set; }

        protected bool IsActive { get; private set; }

        public void Init(Sprite[] frames, float framesPerSecond, IGameEvents events)
        {
            Body = GetComponent<Rigidbody2D>();
            Renderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
            Events = events;

            Body.bodyType = RigidbodyType2D.Kinematic;
            Body.interpolation = RigidbodyInterpolation2D.Interpolate;
            _collider.isTrigger = true;
            Renderer.sortingOrder = 5;

            GetComponent<SpriteAnimator>().Play(frames, framesPerSecond);
            OnInit();
        }

        protected virtual void OnInit()
        {
        }

        protected abstract void Move(float deltaTime);

        private void FixedUpdate()
        {
            if (_dead)
                return;

            if (!IsActive)
            {
                var camera = Camera.main;
                if (camera == null)
                    return;

                var rightEdge = camera.transform.position.x + camera.orthographicSize * camera.aspect;
                if (transform.position.x > rightEdge + ActivationMargin)
                    return;

                IsActive = true;
            }

            Move(Time.fixedDeltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_dead)
                return;

            var player = other.GetComponent<Player>();
            if (player == null || !player.IsAlive)
                return;

            if (player.IsFalling && player.Bottom > _collider.bounds.center.y)
            {
                Defeat();
                player.Bounce();
                Events.EnemyStomped();
            }
            else
            {
                player.Hurt();
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            // Keeps hurting a player who stays inside after their invincibility runs out.
            if (_dead)
                return;

            var player = other.GetComponent<Player>();
            if (player != null && player.IsAlive && !(player.IsFalling && player.Bottom > _collider.bounds.center.y))
                player.Hurt();
        }

        private void Defeat()
        {
            _dead = true;
            _collider.enabled = false;
            StartCoroutine(DefeatAnimation());
        }

        private IEnumerator DefeatAnimation()
        {
            Renderer.flipY = true;
            var velocity = 6f;
            for (var t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                velocity -= PlayerTuning.Gravity * Time.deltaTime;
                transform.position += Vector3.up * (velocity * Time.deltaTime);
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
