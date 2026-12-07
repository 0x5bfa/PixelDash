using UnityEngine;
using UnityEngine.UI;

namespace PixelDash
{
    /// <summary>
    /// The on-screen display, built from code: hearts, coins, stage name and time along the top,
    /// and a message panel in the middle for the title, results and game over.
    /// </summary>
    public sealed class Hud : MonoBehaviour
    {
        private const float HeartSize = 54f;

        private ArtSet _art;
        private Font _font;
        private GameObject _topBar;
        private Image[] _hearts;
        private Text _coins;
        private Text _stage;
        private Text _time;
        private GameObject _panel;
        private Text _panelTitle;
        private Text _panelBody;
        private Text _panelHint;

        public static Hud Create(ArtSet art)
        {
            var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            var hud = go.AddComponent<Hud>();
            hud.Build(art);
            return hud;
        }

        public void ShowTopBar(bool visible) => _topBar.SetActive(visible);

        public void SetHearts(int health)
        {
            for (var i = 0; i < _hearts.Length; i++)
                _hearts[i].sprite = i < health ? _art.heart : _art.heartEmpty;
        }

        public void SetCoins(int collected, int total) => _coins.text = $"{collected} / {total}";

        public void SetStage(string text) => _stage.text = text;

        public void SetTime(float seconds) => _time.text = FormatTime(seconds);

        public void ShowMessage(string title, string body, string hint)
        {
            _panel.SetActive(true);
            _panelTitle.text = title;
            _panelBody.text = body;
            _panelHint.text = hint;
        }

        public void HideMessage() => _panel.SetActive(false);

        public static string FormatTime(float seconds)
        {
            var minutes = (int)(seconds / 60f);
            return $"{minutes}:{seconds - minutes * 60f:00.00}";
        }

        private void Update()
        {
            if (_panel.activeSelf)
            {
                var color = _panelHint.color;
                color.a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
                _panelHint.color = color;
            }
        }

        private void Build(ArtSet art)
        {
            _art = art;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            _topBar = Child("Top Bar", transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -90f), Vector2.zero);

            _hearts = new Image[PlayerTuning.MaxHealth];
            for (var i = 0; i < _hearts.Length; i++)
            {
                var heart = Child($"Heart {i + 1}", _topBar.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                    new Vector2(24f + i * (HeartSize + 6f), -24f - HeartSize), new Vector2(24f + i * (HeartSize + 6f) + HeartSize, -24f));
                _hearts[i] = heart.AddComponent<Image>();
                _hearts[i].sprite = art.heart;
                _hearts[i].preserveAspect = true;
            }

            var coinIcon = Child("Coin Icon", _topBar.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(230f, -78f), new Vector2(230f + HeartSize, -24f));
            var coinImage = coinIcon.AddComponent<Image>();
            coinImage.sprite = art.coinFrames[0];
            coinImage.preserveAspect = true;

            _coins = Label("Coins", _topBar.transform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(292f, -80f), new Vector2(520f, -20f), 36, TextAnchor.MiddleLeft);
            _stage = Label("Stage", _topBar.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(-260f, -80f), new Vector2(260f, -20f), 32, TextAnchor.MiddleCenter);
            _time = Label("Time", _topBar.transform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-260f, -80f), new Vector2(-28f, -20f), 36, TextAnchor.MiddleRight);

            _panel = Child("Message", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-420f, -190f), new Vector2(420f, 190f));
            var background = _panel.AddComponent<Image>();
            background.color = new Color(0.1f, 0.12f, 0.18f, 0.78f);

            _panelTitle = Label("Title", _panel.transform, new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(20f, -130f), new Vector2(-20f, -20f), 72, TextAnchor.MiddleCenter);
            _panelBody = Label("Body", _panel.transform, new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(20f, 90f), new Vector2(-20f, -130f), 30, TextAnchor.MiddleCenter);
            _panelHint = Label("Hint", _panel.transform, new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(20f, 20f), new Vector2(-20f, 90f), 30, TextAnchor.MiddleCenter);
            _panelHint.color = new Color(1f, 0.86f, 0.35f);

            HideMessage();
        }

        private static GameObject Child(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return go;
        }

        private Text Label(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            int size, TextAnchor alignment)
        {
            var go = Child(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var text = go.AddComponent<Text>();
            text.font = _font;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(3f, -3f);
            return text;
        }
    }
}
