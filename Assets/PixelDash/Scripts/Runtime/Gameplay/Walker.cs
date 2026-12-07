using UnityEngine;

namespace PixelDash
{
    /// <summary>Walks along the ground towards the player and turns around at walls and ledges.</summary>
    public sealed class Walker : Enemy
    {
        private const float Speed = 1.6f;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[2];
        private ContactFilter2D _solidFilter;
        private float _direction = -1f;

        protected override void OnInit()
        {
            _solidFilter = new ContactFilter2D { useTriggers = false };
        }

        protected override void Move(float deltaTime)
        {
            var position = Body.position;

            var wallAhead = Physics2D.Raycast(position + new Vector2(_direction * 0.42f, 0.35f),
                new Vector2(_direction, 0f), _solidFilter, _hits, 0.1f) > 0;
            var groundAhead = Physics2D.Raycast(position + new Vector2(_direction * 0.5f, 0.1f),
                Vector2.down, _solidFilter, _hits, 0.35f) > 0;

            if (wallAhead || !groundAhead)
                _direction = -_direction;

            Renderer.flipX = _direction > 0f;
            Body.MovePosition(position + new Vector2(_direction * Speed * deltaTime, 0f));
        }
    }
}
