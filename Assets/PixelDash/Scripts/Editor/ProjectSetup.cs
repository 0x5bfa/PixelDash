using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PixelDash.Editor
{
    /// <summary>
    /// Creates the generated project content from code: the art set and the main scene.
    /// Safe to run again; it overwrites what it created before.
    /// </summary>
    public static class ProjectSetup
    {
        public const string Root = "Assets/PixelDash";
        public const string ArtSetPath = Root + "/Data/artset_main.asset";
        public const string ScenePath = Root + "/Scenes/Main.unity";
        public const string StagesFolder = Root + "/Stages";

        private const string Tiles = Root + "/Art/Kenney/Tiles/";
        private const string Characters = Root + "/Art/Kenney/Characters/";
        private const string Backgrounds = Root + "/Art/Kenney/Backgrounds/";

        [MenuItem("Tools/PixelDash/Run Project Setup")]
        public static void Run()
        {
            var art = CreateArtSet();
            CreateScene(art);
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[PixelDash] Project setup finished.");
        }

        public static void RunAndExit()
        {
            Run();
            EditorApplication.Exit(0);
        }

        private static ArtSet CreateArtSet()
        {
            var art = AssetDatabase.LoadAssetAtPath<ArtSet>(ArtSetPath);
            if (art == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ArtSetPath));
                art = ScriptableObject.CreateInstance<ArtSet>();
                AssetDatabase.CreateAsset(art, ArtSetPath);
            }

            art.groundLeft = Tile(121);
            art.ground = Tile(122);
            art.groundRight = Tile(123);
            art.groundSingle = Tile(120);

            art.platformLeft = Tile(48);
            art.platformMiddle = Tile(49);
            art.platformRight = Tile(50);
            art.platformSingle = Tile(47);
            art.block = Tile(6);
            art.spikes = Tile(68);
            art.doorTop = Tile(130);
            art.doorBottom = Tile(150);

            art.heart = Tile(44);
            art.heartEmpty = Tile(46);
            art.coinFrames = new[] { Tile(151), Tile(152) };

            art.playerFrames = new[] { Character(0), Character(1) };
            art.walkerFrames = new[] { Character(18), Character(19) };
            art.flyerFrames = new[] { Character(24), Character(25), Character(26), Character(25) };

            art.themes = new[]
            {
                Theme("Meadow", top: 0, sky: 6, hills: new[] { 14, 15 }, fill: 22, decorations: new[] { 124, 125, 126 }),
                Theme("Dunes", top: 40, sky: 4, hills: new[] { 12, 13 }, fill: 20, decorations: new[] { 127, 124 }),
                Theme("Snowfield", top: 80, sky: 0, hills: new[] { 8, 9, 10, 11 }, fill: 16, decorations: new[] { 145, 126 }),
            };

            EditorUtility.SetDirty(art);
            return art;
        }

        /// <param name="top">The single-tile ground top; the left, middle and right tops follow it.</param>
        private static StageTheme Theme(string name, int top, int sky, int[] hills, int fill, int[] decorations)
        {
            return new StageTheme
            {
                name = name,
                skyColor = SampleColor(Backgrounds + Name(sky)),
                topSingle = Tile(top),
                topLeft = Tile(top + 1),
                top = Tile(top + 2),
                topRight = Tile(top + 3),
                hills = hills.Select(Background).ToArray(),
                backgroundFill = Background(fill),
                decorations = decorations.Select(Tile).ToArray(),
            };
        }

        private static Color SampleColor(string path)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(File.ReadAllBytes(path));
            var color = texture.GetPixel(texture.width / 2, texture.height / 2);
            Object.DestroyImmediate(texture);
            return color;
        }

        private static string Name(int index) => $"tile_{index:0000}.png";

        private static Sprite Tile(int index) => Load(Tiles + Name(index));

        private static Sprite Character(int index) => Load(Characters + Name(index));

        private static Sprite Background(int index) => Load(Backgrounds + Name(index));

        private static Sprite Load(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
                throw new FileNotFoundException($"No sprite at {path}. Is the art imported?");
            return sprite;
        }

        private static void CreateScene(ArtSet art)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = art.themes[0].skyColor;

            var game = new GameObject("Game").AddComponent<Game>();
            var serialized = new SerializedObject(game);
            serialized.FindProperty("art").objectReferenceValue = art;

            var stages = serialized.FindProperty("stages");
            var stageAssets = AssetDatabase.FindAssets("t:TextAsset", new[] { StagesFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => Path.GetFileName(path).StartsWith("stage_"))
                .OrderBy(path => path)
                .Select(AssetDatabase.LoadAssetAtPath<TextAsset>)
                .ToArray();
            stages.arraySize = stageAssets.Length;
            for (var i = 0; i < stageAssets.Length; i++)
                stages.GetArrayElementAtIndex(i).objectReferenceValue = stageAssets[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "PixelDash";
            PlayerSettings.productName = "PixelDash";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
        }
    }
}
