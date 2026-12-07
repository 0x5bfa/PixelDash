using System.Collections;
using UnityEngine;

namespace PixelDash
{
    /// <summary>Runs the stages in order: restart a stage on death, go to the next one at the goal.</summary>
    public sealed class Game : MonoBehaviour, IGameEvents
    {
        [SerializeField] private ArtSet art;
        [SerializeField] private TextAsset[] stages;

        private Camera _camera;
        private CameraFollow _follow;
        private Stage _stage;
        private int _stageIndex;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _camera = Camera.main;
            _follow = _camera.GetComponent<CameraFollow>();
            if (_follow == null)
                _follow = _camera.gameObject.AddComponent<CameraFollow>();
        }

        private void Start()
        {
            StartStage(0);
        }

        private void StartStage(int index)
        {
            if (_stage != null)
                Destroy(_stage.gameObject);

            _stageIndex = index;
            var data = StageData.Parse(stages[index].text);
            _stage = StageBuilder.Build(data, art, this);
            _camera.backgroundColor = art.GetTheme(data.Theme).skyColor;
            _follow.Follow(_stage.Player.transform, data.Width, data.Height);
            _stage.Player.Begin();
        }

        private IEnumerator AfterDelay(float seconds, System.Action action)
        {
            yield return new WaitForSeconds(seconds);
            action();
        }

        void IGameEvents.Jumped()
        {
        }

        void IGameEvents.CoinCollected()
        {
        }

        void IGameEvents.HeartCollected(int health)
        {
        }

        void IGameEvents.EnemyStomped()
        {
        }

        void IGameEvents.PlayerHurt(int health)
        {
        }

        void IGameEvents.PlayerDied()
        {
            StartStage(_stageIndex);
        }

        void IGameEvents.GoalReached()
        {
            StartCoroutine(AfterDelay(1.5f, () => StartStage((_stageIndex + 1) % stages.Length)));
        }
    }
}
