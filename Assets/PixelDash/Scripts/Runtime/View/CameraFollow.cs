using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// Keeps the runner in the left third of the screen so the player sees what is coming,
    /// follows vertically with a little lag, and never shows outside the stage's sides.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        private const float LookAhead = 0.35f;
        private const float VerticalOffset = 1.5f;
        private const float VerticalSmoothTime = 0.25f;

        private Camera _camera;
        private Transform _target;
        private float _stageWidth;
        private float _stageHeight;
        private float _verticalVelocity;

        public void Follow(Transform target, float stageWidth, float stageHeight)
        {
            _camera = GetComponent<Camera>();
            _target = target;
            _stageWidth = stageWidth;
            _stageHeight = stageHeight;
            _verticalVelocity = 0f;
            transform.position = Clamp(Desired());
        }

        private void LateUpdate()
        {
            if (_target == null)
                return;

            var desired = Desired();
            var y = Mathf.SmoothDamp(transform.position.y, desired.y, ref _verticalVelocity, VerticalSmoothTime);
            transform.position = Clamp(new Vector3(desired.x, y, desired.z));
        }

        private Vector3 Desired()
        {
            var halfWidth = _camera.orthographicSize * _camera.aspect;
            var position = _target.position;
            return new Vector3(position.x + halfWidth * LookAhead, position.y + VerticalOffset, transform.position.z);
        }

        private Vector3 Clamp(Vector3 position)
        {
            var halfHeight = _camera.orthographicSize;
            var halfWidth = halfHeight * _camera.aspect;

            position.x = Mathf.Clamp(position.x, halfWidth, Mathf.Max(halfWidth, _stageWidth - halfWidth));
            position.y = Mathf.Clamp(position.y, halfHeight - 1f, Mathf.Max(halfHeight - 1f, _stageHeight - halfHeight + 1f));
            return position;
        }
    }
}
