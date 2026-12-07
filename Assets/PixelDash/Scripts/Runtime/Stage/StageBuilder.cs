using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace PixelDash
{
    /// <summary>Turns <see cref="StageData"/> into tilemaps and GameObjects. Cell (x, y) covers world [x, x+1) × [y, y+1).</summary>
    public static class StageBuilder
    {
        private const int DecorationEvery = 5;

        public static Stage Build(StageData data, ArtSet art, IGameEvents events)
        {
            var theme = art.GetTheme(data.Theme);
            var root = new GameObject($"Stage: {data.Title}");
            var stage = root.AddComponent<Stage>();
            var tiles = new Dictionary<Sprite, Tile>();

            var grid = new GameObject("Grid", typeof(Grid));
            grid.transform.SetParent(root.transform, false);

            var ground = CreateTilemap(grid.transform, "Ground", oneWay: false);
            var platforms = CreateTilemap(grid.transform, "Platforms", oneWay: true);

            var coins = 0;
            Player player = null;

            for (var y = 0; y < data.Height; y++)
            {
                for (var x = 0; x < data.Width; x++)
                {
                    var cell = new Vector3Int(x, y, 0);
                    var center = new Vector3(x + 0.5f, y + 0.5f, 0f);
                    var feet = new Vector3(x + 0.5f, y, 0f);

                    switch (data[x, y])
                    {
                        case StageData.Ground:
                            ground.SetTile(cell, GetTile(tiles, GroundSprite(data, art, theme, x, y)));
                            break;

                        case StageData.Block:
                            ground.SetTile(cell, GetTile(tiles, art.block));
                            break;

                        case StageData.Platform:
                            platforms.SetTile(cell, GetTile(tiles, PlatformSprite(data, art, x, y)));
                            break;

                        case StageData.Coin:
                            coins++;
                            var coin = CreateSprite(root.transform, "Coin", center, art.coinFrames[0], 3);
                            coin.AddComponent<SpriteAnimator>().Play(art.coinFrames, 6f);
                            AddTrigger<CircleCollider2D>(coin).radius = 0.35f;
                            coin.AddComponent<Coin>().Init(events);
                            break;

                        case StageData.Heart:
                            var heart = CreateSprite(root.transform, "Heart", center, art.heart, 3);
                            AddTrigger<CircleCollider2D>(heart).radius = 0.35f;
                            heart.AddComponent<HeartPickup>().Init(events);
                            break;

                        case StageData.Spikes:
                            var spikes = CreateSprite(root.transform, "Spikes", center, art.spikes, 2);
                            var spikeBox = AddTrigger<BoxCollider2D>(spikes);
                            spikeBox.size = new Vector2(0.8f, 0.4f);
                            spikeBox.offset = new Vector2(0f, -0.25f);
                            spikes.AddComponent<Hazard>().Init(events);
                            break;

                        case StageData.Walker:
                            CreateEnemy<Walker>(root.transform, "Walker", feet, art.walkerFrames, 6f, events,
                                new Vector2(0.8f, 0.65f), new Vector2(0f, 0.33f));
                            break;

                        case StageData.Flyer:
                            CreateEnemy<Flyer>(root.transform, "Flyer", center, art.flyerFrames, 8f, events,
                                new Vector2(0.8f, 0.6f), new Vector2(0f, 0.45f));
                            break;

                        case StageData.Goal:
                            CreateSprite(root.transform, "Door (top)", center + Vector3.up, art.doorTop, 2);
                            var door = CreateSprite(root.transform, "Door", center, art.doorBottom, 2);
                            var doorBox = AddTrigger<BoxCollider2D>(door);
                            doorBox.size = new Vector2(0.5f, 1.8f);
                            doorBox.offset = new Vector2(0f, 0.5f);
                            door.AddComponent<Goal>().Init(events);
                            break;

                        case StageData.PlayerStart:
                            var go = new GameObject("Player", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D));
                            go.transform.SetParent(root.transform, false);
                            go.transform.position = feet;
                            player = go.AddComponent<Player>();
                            player.Init(art.playerFrames, events);
                            break;
                    }
                }
            }

            AddDecorations(root.transform, data, theme);
            ParallaxBackground.Create(root.transform, theme, data.Width);

            stage.Init(data, player, coins);
            return stage;
        }

        private static Tilemap CreateTilemap(Transform parent, string name, bool oneWay)
        {
            var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
            go.transform.SetParent(parent, false);

            var body = go.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;

            var composite = go.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;

            var collider = go.AddComponent<TilemapCollider2D>();
            collider.compositeOperation = Collider2D.CompositeOperation.Merge;

            if (oneWay)
            {
                var effector = go.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
                composite.usedByEffector = true;
            }

            go.GetComponent<TilemapRenderer>().sortingOrder = 0;
            return go.GetComponent<Tilemap>();
        }

        private static Tile GetTile(Dictionary<Sprite, Tile> cache, Sprite sprite)
        {
            if (!cache.TryGetValue(sprite, out var tile))
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = Tile.ColliderType.Grid;
                cache.Add(sprite, tile);
            }

            return tile;
        }

        private static Sprite GroundSprite(StageData data, ArtSet art, StageTheme theme, int x, int y)
        {
            var left = data[x - 1, y] == StageData.Ground;
            var right = data[x + 1, y] == StageData.Ground;
            var covered = data.IsSolid(x, y + 1);

            if (!covered)
                return left ? right ? theme.top : theme.topRight : right ? theme.topLeft : theme.topSingle;

            return left ? right ? art.ground : art.groundRight : right ? art.groundLeft : art.groundSingle;
        }

        private static Sprite PlatformSprite(StageData data, ArtSet art, int x, int y)
        {
            var left = data[x - 1, y] == StageData.Platform;
            var right = data[x + 1, y] == StageData.Platform;
            return left ? right ? art.platformMiddle : art.platformRight : right ? art.platformLeft : art.platformSingle;
        }

        private static void AddDecorations(Transform parent, StageData data, StageTheme theme)
        {
            if (theme.decorations == null || theme.decorations.Length == 0)
                return;

            for (var x = 0; x < data.Width; x++)
            {
                // A fixed pseudo-random pattern, so a stage always looks the same.
                var hash = (x * 73856093) ^ (data.Width * 19349663);
                if ((hash & 0x7fffffff) % DecorationEvery != 0)
                    continue;

                for (var y = data.Height - 2; y >= 0; y--)
                {
                    if (data[x, y] != StageData.Ground)
                        continue;

                    if (data[x, y + 1] == StageData.Empty && data[x, y + 2] == StageData.Empty)
                    {
                        var sprite = theme.decorations[(hash & 0x7fffffff) / DecorationEvery % theme.decorations.Length];
                        CreateSprite(parent, "Decoration", new Vector3(x + 0.5f, y + 1.5f, 0f), sprite, 1);
                    }

                    break;
                }
            }
        }

        private static GameObject CreateSprite(Transform parent, string name, Vector3 position, Sprite sprite, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return go;
        }

        private static T AddTrigger<T>(GameObject go) where T : Collider2D
        {
            var collider = go.AddComponent<T>();
            collider.isTrigger = true;
            return collider;
        }

        private static void CreateEnemy<T>(Transform parent, string name, Vector3 position, Sprite[] frames, float fps,
            IGameEvents events, Vector2 size, Vector2 offset) where T : Enemy
        {
            var go = CreateSprite(parent, name, position, frames[0], 5);
            go.AddComponent<Rigidbody2D>();
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.offset = offset;
            go.AddComponent<SpriteAnimator>();
            go.AddComponent<T>().Init(frames, fps, events);
        }
    }
}
