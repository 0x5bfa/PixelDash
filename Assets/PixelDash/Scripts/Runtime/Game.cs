using System.Collections;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// The game flow: title → stage intro → playing → clear or game over → next stage → all clear → title.
    /// Also turns gameplay events into sound and HUD updates.
    /// </summary>
    public sealed class Game : MonoBehaviour, IGameEvents
    {
        private enum Phase
        {
            Title,
            Intro,
            Playing,
            Cleared,
            GameOver,
            AllCleared,
        }

        private const float IntroTime = 1.2f;
        private const float ResultDelay = 1.0f;

        [SerializeField] private ArtSet art;
        [SerializeField] private TextAsset[] stages;

        private Camera _camera;
        private CameraFollow _follow;
        private Hud _hud;
        private SoundEffects _sound;

        private Phase _phase;
        private Stage _stage;
        private int _stageIndex;
        private int _coins;
        private int _totalCoins;
        private float _time;
        private bool _acceptTap;

        public bool IsPlaying => _phase == Phase.Playing;

        public Stage CurrentStage => _stage;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _camera = Camera.main;
            _follow = _camera.GetComponent<CameraFollow>();
            if (_follow == null)
                _follow = _camera.gameObject.AddComponent<CameraFollow>();

            _hud = Hud.Create(art);
            _sound = new SoundEffects(gameObject);
        }

        private void Start()
        {
            ShowTitle();
        }

        private void Update()
        {
            if (_phase == Phase.Playing)
            {
                _time += Time.deltaTime;
                _hud.SetTime(_time);
            }

            if (_acceptTap && GameInput.Pressed)
                OnTap();
        }

        /// <summary>Starts from the first stage, as tapping on the title screen does.</summary>
        public void StartNewGame()
        {
            _totalCoins = 0;
            StartStage(0);
        }

        private void OnTap()
        {
            _acceptTap = false;
            switch (_phase)
            {
                case Phase.Title:
                    _sound.Play(_sound.Start);
                    StartNewGame();
                    break;
                case Phase.Cleared:
                    if (_stageIndex + 1 < stages.Length)
                        StartStage(_stageIndex + 1);
                    else
                        ShowAllCleared();
                    break;
                case Phase.GameOver:
                    StartStage(_stageIndex);
                    break;
                case Phase.AllCleared:
                    ShowTitle();
                    break;
            }
        }

        private void ShowTitle()
        {
            _phase = Phase.Title;
            DestroyStage();

            // Show the first stage behind the title, without a player running.
            var data = StageData.Parse(stages[0].text);
            _stage = StageBuilder.Build(data, art, this);
            _camera.backgroundColor = art.GetTheme(data.Theme).skyColor;
            _follow.Follow(_stage.Player.transform, data.Width, data.Height);

            _hud.ShowTopBar(false);
            _hud.ShowMessage("PIXEL DASH", "Run, jump and reach the door!\nTap / Click / Space to jump. Hold to jump higher.", "TAP TO START");
            _acceptTap = true;
        }

        private void StartStage(int index)
        {
            DestroyStage();
            _stageIndex = index;
            _coins = 0;
            _time = 0f;

            var data = StageData.Parse(stages[index].text);
            _stage = StageBuilder.Build(data, art, this);
            _camera.backgroundColor = art.GetTheme(data.Theme).skyColor;
            _follow.Follow(_stage.Player.transform, data.Width, data.Height);

            _hud.ShowTopBar(true);
            _hud.SetHearts(_stage.Player.Health);
            _hud.SetCoins(0, _stage.CoinTotal);
            _hud.SetStage($"STAGE {index + 1}");
            _hud.SetTime(0f);
            _hud.ShowMessage($"STAGE {index + 1}", data.Title, "READY...");

            _phase = Phase.Intro;
            StartCoroutine(BeginAfterIntro(_stage));
        }

        private IEnumerator BeginAfterIntro(Stage stage)
        {
            yield return new WaitForSeconds(IntroTime);
            if (_stage != stage || _phase != Phase.Intro)
                yield break;

            _hud.HideMessage();
            _phase = Phase.Playing;
            stage.Player.Begin();
        }

        private void ShowAllCleared()
        {
            _phase = Phase.AllCleared;
            _hud.ShowTopBar(false);
            _hud.ShowMessage("ALL CLEAR!", $"You finished every stage.\nCoins collected: {_totalCoins}", "TAP TO RETURN TO TITLE");
            _acceptTap = true;
        }

        private void DestroyStage()
        {
            StopAllCoroutines();
            if (_stage != null)
                Destroy(_stage.gameObject);
            _stage = null;
        }

        private IEnumerator AfterDelay(float seconds, System.Action action)
        {
            yield return new WaitForSeconds(seconds);
            action();
        }

        void IGameEvents.Jumped() => _sound.Play(_sound.Jump);

        void IGameEvents.CoinCollected()
        {
            _coins++;
            _hud.SetCoins(_coins, _stage.CoinTotal);
            _sound.Play(_sound.Coin);
        }

        void IGameEvents.HeartCollected(int health)
        {
            _hud.SetHearts(health);
            _sound.Play(_sound.Heart);
        }

        void IGameEvents.EnemyStomped() => _sound.Play(_sound.Stomp);

        void IGameEvents.PlayerHurt(int health)
        {
            _hud.SetHearts(health);
            _sound.Play(_sound.Hurt);
        }

        void IGameEvents.PlayerDied()
        {
            _phase = Phase.GameOver;
            _sound.Play(_sound.GameOver);
            _hud.ShowMessage("GAME OVER", _stage.Data.Title, "TAP TO TRY AGAIN");
            _acceptTap = true;
        }

        void IGameEvents.GoalReached()
        {
            _phase = Phase.Cleared;
            _sound.Play(_sound.Clear);
            _totalCoins += _coins;

            var stageNumber = _stageIndex + 1;
            var newRecord = BestRecords.Submit(stageNumber, _coins, _time);
            var best = BestRecords.Get(stageNumber);
            var body = $"Coins  {_coins} / {_stage.CoinTotal}\nTime  {Hud.FormatTime(_time)}\n" +
                       (newRecord ? "NEW RECORD!" : $"Best  {best.Coins} coins, {Hud.FormatTime(best.Time)}");
            var hint = stageNumber < stages.Length ? "TAP FOR NEXT STAGE" : "TAP TO CONTINUE";

            StartCoroutine(AfterDelay(ResultDelay, () =>
            {
                _hud.ShowMessage("STAGE CLEAR!", body, hint);
                _acceptTap = true;
            }));
        }
    }
}
