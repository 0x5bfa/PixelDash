using System;
using UnityEngine;

namespace PixelDash
{
    /// <summary>Every sprite the game draws, in one asset so that stages and code never refer to files.</summary>
    [CreateAssetMenu(menuName = "PixelDash/Art Set")]
    public sealed class ArtSet : ScriptableObject
    {
        [Header("Ground fill (shared by every theme)")]
        public Sprite groundLeft;
        public Sprite ground;
        public Sprite groundRight;
        public Sprite groundSingle;

        [Header("Blocks")]
        public Sprite platformLeft;
        public Sprite platformMiddle;
        public Sprite platformRight;
        public Sprite platformSingle;
        public Sprite block;
        public Sprite spikes;
        public Sprite doorTop;
        public Sprite doorBottom;

        [Header("Items")]
        public Sprite heart;
        public Sprite heartEmpty;
        public Sprite[] coinFrames;

        [Header("Characters")]
        public Sprite[] playerFrames;
        public Sprite[] walkerFrames;
        public Sprite[] flyerFrames;

        [Header("Themes (indexed by a stage's theme number)")]
        public StageTheme[] themes;

        public StageTheme GetTheme(int index)
        {
            return themes[Mathf.Clamp(index, 0, themes.Length - 1)];
        }
    }

    /// <summary>The look of one stage: grass/sand/snow tops, background layers and decorations.</summary>
    [Serializable]
    public sealed class StageTheme
    {
        public string name;
        public Color skyColor;

        [Header("Ground tops")]
        public Sprite topLeft;
        public Sprite top;
        public Sprite topRight;
        public Sprite topSingle;

        [Header("Background")]
        public Sprite[] hills;
        public Sprite backgroundFill;

        [Header("Decorations placed on the ground")]
        public Sprite[] decorations;
    }
}
