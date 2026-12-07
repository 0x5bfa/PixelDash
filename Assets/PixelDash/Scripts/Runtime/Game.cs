using System.Collections;
using TypedAddressables;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PixelDash
{
    /// <summary>
    /// The game flow: title → stage intro → playing → clear or game over → next stage → all clear → title.
    /// Content (the art set and each stage) is loaded through Addressables with typed keys, and the
    /// number of stages is whatever the catalog contains.
    /// </summary>
    public sealed class Game : MonoBehaviour, IGameEvents
    {
        private enum Phase
        {
            Loading,
            Title,
            Intro,
            Playing,
            Cleared,
            GameOver,
            AllCleared,
        }

        private const float IntroTime = 1.2f;
        private const float ResultDelay = 1.0f;

        private Camera _camera;
        private CameraFollow _follow;
        private Hud _hud;
        private SoundEffects _sound;
        private ArtSet _art;
        private AsyncOperationHandle<ArtSet> _artHandle;
        private int _stageCount;

        private Phase _phase = Phase.Loading;
        private Stage _stage;
        private int _stageIndex;
        private int _load;
        private int _coins;
        private int _totalCoins;
        private float _time;
        private bool _acceptTap;

        public bool IsPlaying => _phase == Phase.Playing;

        public Stage CurrentStage => _stage;

        public int StageCount => _stageCount;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _camera = Camera.main;
            _follow = _camera.GetComponent<CameraFollow>();
            if (_follow == null)
                _follow = _camera.gameObject.AddComponent<CameraFollow>();

            _sound = new SoundEffects(gameObject);
        }

        private IEnumerator Start()
        {
            _artHandle = ArtSetKey.Main.LoadAssetAsync();
            yield return _artHandle;
            if (_artHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"[PixelDash] Could not load the art set: {_artHandle.OperationException}");
                yield break;
            }

            _art = _artHandle.Result;
            _hud = Hud.Create(_art);

            yield return Content.CountStages(count => _stageCount = count);
            if (_stageCount == 0)
            {
                Debug.LogError("[PixelDash] No stages found. Are stage_01.txt and up registered in Addressables?");
                yield break;
            }

            Debug.Log($"[PixelDash] Content loaded: {_stageCount} stages.");

            yield return ShowTitle();
        }

        private void OnDestroy()
        {
            if (_artHandle.IsValid())
                Addressables.Release(_artHandle);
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
            StartCoroutine(StartStage(0));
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
                    if (_stageIndex + 1 < _stageCount)
                        StartCoroutine(StartStage(_stageIndex + 1));
                    else
                        ShowAllCleared();
                    break;
                case Phase.GameOver:
                    StartCoroutine(StartStage(_stageIndex));
                    break;
                case Phase.AllCleared:
                    StartCoroutine(ShowTitle());
                    break;
            }
        }

        private IEnumerator ShowTitle()
        {
            _phase = Phase.Title;
            _hud.ShowTopBar(false);
            _hud.ShowMessage("PIXEL DASH", "Run, jump and reach the door!\nTap / Click / Space to jump. Hold to jump higher.", "");

            // Show the first stage behind the title, without a player running.
            StageData data = null;
            var load = ++_load;
            yield return Content.LoadStage(new StageKey(1), d => data = d);
            if (load != _load)
                yield break;

            BuildStage(data);
            _hud.ShowMessage("PIXEL DASH", "Run, jump and reach the door!\nTap / Click / Space to jump. Hold to jump higher.", "TAP TO START");
            _acceptTap = true;
        }

        private IEnumerator StartStage(int index)
        {
            _phase = Phase.Intro;
            _stageIndex = index;
            _coins = 0;
            _time = 0f;

            StageData data = null;
            var load = ++_load;
            yield return Content.LoadStage(new StageKey(index + 1), d => data = d);
            if (load != _load)
                yield break;

            BuildStage(data);

            _hud.ShowTopBar(true);
            _hud.SetHearts(_stage.Player.Health);
            _hud.SetCoins(0, _stage.CoinTotal);
            _hud.SetStage($"STAGE {index + 1}");
            _hud.SetTime(0f);
            _hud.ShowMessage($"STAGE {index + 1}", data.Title, "READY...");

            yield return new WaitForSeconds(IntroTime);
            if (load != _load)
                yield break;

            _hud.HideMessage();
            _phase = Phase.Playing;
            _stage.Player.Begin();
        }

        private void BuildStage(StageData data)
        {
            if (_stage != null)
                Destroy(_stage.gameObject);

            _stage = StageBuilder.Build(data, _art, this);
            _camera.backgroundColor = _art.GetTheme(data.Theme).skyColor;
            _follow.Follow(_stage.Player.transform, data.Width, data.Height);
        }

        private void ShowAllCleared()
        {
            _phase = Phase.AllCleared;
            _hud.ShowTopBar(false);
            _hud.ShowMessage("ALL CLEAR!", $"You finished all {_stageCount} stages.\nCoins collected: {_totalCoins}", "TAP TO RETURN TO TITLE");
            _acceptTap = true;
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
            var hint = stageNumber < _stageCount ? "TAP FOR NEXT STAGE" : "TAP TO CONTINUE";
            var stage = _stage;

            StartCoroutine(ShowResultAfterDelay(stage, body, hint));
        }

        private IEnumerator ShowResultAfterDelay(Stage stage, string body, string hint)
        {
            yield return new WaitForSeconds(ResultDelay);
            if (stage != _stage || _phase != Phase.Cleared)
                yield break;

            _hud.ShowMessage("STAGE CLEAR!", body, hint);
            _acceptTap = true;
        }
    }
}
