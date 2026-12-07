using UnityEngine;

namespace PixelDash
{
    /// <summary>Hovers in place, bobbing up and down and drifting a little sideways.</summary>
    public sealed class Flyer : Enemy
    {
        private const float BobHeight = 0.9f;
        private const float BobSpeed = 2.2f;
        private const float DriftWidth = 1.2f;
        private const float DriftSpeed = 1.1f;

        private Vector2 _origin;
        private float _time;

        protected override void OnInit()
        {
            _origin = Body.position;
            _time = Random.value * 10f;
        }

        protected override void Move(float deltaTime)
        {
            _time += deltaTime;
            var offset = new Vector2(Mathf.Sin(_time * DriftSpeed) * DriftWidth, Mathf.Sin(_time * BobSpeed) * BobHeight);
            Renderer.flipX = Mathf.Cos(_time * DriftSpeed) > 0f;
            Body.MovePosition(_origin + offset);
        }
    }
}
