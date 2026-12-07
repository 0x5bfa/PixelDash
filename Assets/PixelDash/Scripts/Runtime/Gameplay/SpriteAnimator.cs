using UnityEngine;

namespace PixelDash
{
    /// <summary>Loops through a few sprites at a fixed rate.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite[] _frames;
        private float _framesPerSecond;
        private float _time;

        public void Play(Sprite[] frames, float framesPerSecond)
        {
            _renderer = GetComponent<SpriteRenderer>();
            _frames = frames;
            _framesPerSecond = framesPerSecond;
            _time = Random.value;
            Apply();
        }

        private void Update()
        {
            _time += Time.deltaTime;
            Apply();
        }

        private void Apply()
        {
            if (_frames == null || _frames.Length == 0)
                return;

            _renderer.sprite = _frames[(int)(_time * _framesPerSecond) % _frames.Length];
        }
    }
}
