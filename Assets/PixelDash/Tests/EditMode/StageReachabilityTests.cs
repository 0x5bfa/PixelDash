using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PixelDash.Tests
{
    /// <summary>
    /// Checks that every shipped stage can be finished: a rough search over the places the runner can
    /// stand, moving only rightwards with jumps that fit <see cref="PlayerTuning"/>.
    /// </summary>
    /// <remarks>
    /// Approximate by design: it ignores ceilings and enemies and keeps a margin on jump height and
    /// distance, so a stage that passes should be comfortably playable, not just barely possible.
    /// </remarks>
    public class StageReachabilityTests
    {
        private const string StagesFolder = "Assets/PixelDash/Stages";
        private const float HeightMargin = 0.4f;
        private const float DistanceMargin = 0.6f;

        /// <summary>
        /// Extra reach of a jump compared with centre-to-centre distance: the runner can take off from
        /// the very edge (coyote time) and land with only its front on the far tile.
        /// </summary>
        private const float EdgeAllowance = 0.8f;

        /// <summary>How far ahead of its centre the runner's front edge is.</summary>
        private const float HalfWidth = 0.35f;

        private static IEnumerable<string> StageFiles()
        {
            return Directory.GetFiles(StagesFolder, "stage_*.txt").OrderBy(path => path);
        }

        [Test]
        public void ThereAreStages()
        {
            Assert.That(StageFiles(), Is.Not.Empty);
        }

        [TestCaseSource(nameof(StageFiles))]
        public void Stage_ParsesAndHasCoins(string path)
        {
            var stage = StageData.Parse(File.ReadAllText(path));

            Assert.That(stage.Count(StageData.Coin), Is.GreaterThan(0));
            Assert.That(stage.IsStandable(stage.PlayerStartCell.x, stage.PlayerStartCell.y - 1), Is.True, "The player must start on the ground.");
            Assert.That(stage.IsStandable(stage.GoalCell.x, stage.GoalCell.y - 1), Is.True, "The goal must stand on the ground.");
        }

        [TestCaseSource(nameof(StageFiles))]
        public void Stage_GoalIsReachable(string path)
        {
            var stage = StageData.Parse(File.ReadAllText(path));
            var reached = Explore(stage);

            Assert.That(reached.Contains(stage.GoalCell), Is.True,
                $"The goal at {stage.GoalCell} cannot be reached. Furthest reachable column: {reached.Max(cell => cell.x)}.");
        }

        [Test]
        public void Explore_StopsAtAGapThatIsTooWide()
        {
            var stage = StageData.Parse("---\nP.........G\n##.......##\n");

            Assert.That(Explore(stage).Contains(stage.GoalCell), Is.False);
        }

        [Test]
        public void Explore_StopsAtAWallThatIsTooHigh()
        {
            var stage = StageData.Parse("---\n....#..\n....#..\n....#..\n....#..\nP...#.G\n#######\n");

            Assert.That(Explore(stage).Contains(stage.GoalCell), Is.False);
        }

        /// <summary>Every cell the runner can stand in, starting from the player start.</summary>
        private static HashSet<Vector2Int> Explore(StageData stage)
        {
            var reached = new HashSet<Vector2Int> { stage.PlayerStartCell };
            var queue = new Queue<Vector2Int>(reached);
            var maxRise = Mathf.FloorToInt(PlayerTuning.MaxJumpHeight - HeightMargin);

            while (queue.Count > 0)
            {
                var from = queue.Dequeue();
                foreach (var to in Moves(stage, from, maxRise))
                {
                    if (reached.Add(to))
                        queue.Enqueue(to);
                }
            }

            return reached;
        }

        private static IEnumerable<Vector2Int> Moves(StageData stage, Vector2Int from, int maxRise)
        {
            // Running on: the next cell, one tile down, or one tile up (the automatic hop).
            for (var dy = -1; dy <= 1; dy++)
            {
                var to = new Vector2Int(from.x + 1, from.y + dy);
                if (CanStand(stage, to))
                    yield return to;
            }

            // Jumping: land anywhere the arc can reach without flying into a wall on the way.
            for (var dy = -stage.Height; dy <= maxRise; dy++)
            {
                var landing = PlayerTuning.LandingTime(dy);
                if (float.IsNaN(landing))
                    continue;

                var farthest = Mathf.FloorToInt(PlayerTuning.RunSpeed * landing + EdgeAllowance - DistanceMargin);
                var nearest = Mathf.CeilToInt(PlayerTuning.RunSpeed * PlayerTuning.RisingTime(dy) - 0.5f);

                for (var dx = Mathf.Max(1, nearest); dx <= farthest; dx++)
                {
                    var to = new Vector2Int(from.x + dx, from.y + dy);
                    if (CanStand(stage, to) && !ArcHitsWall(stage, from, to, maxRise))
                        yield return to;
                }
            }
        }

        /// <summary>
        /// Whether a full jump from <paramref name="from"/> runs into a column that is taller than the arc
        /// at the moment the runner's front edge reaches it. A full jump is the highest arc, so if it is
        /// blocked, every jump is.
        /// </summary>
        private static bool ArcHitsWall(StageData stage, Vector2Int from, Vector2Int to, int maxRise)
        {
            for (var x = from.x + 1; x <= to.x; x++)
            {
                var top = ColumnTop(stage, x, from.y + maxRise + 1);
                if (top <= Mathf.Min(from.y, to.y))
                    continue;

                var distance = Mathf.Max(0f, x - from.x - 0.5f - HalfWidth);
                var time = distance / PlayerTuning.RunSpeed;
                var height = PlayerTuning.JumpVelocity * time - 0.5f * PlayerTuning.Gravity * time * time;

                if (top > from.y + height)
                    return true;
            }

            return false;
        }

        /// <summary>The y just above the highest solid tile of a column, looking no higher than <paramref name="limit"/>.</summary>
        private static int ColumnTop(StageData stage, int x, int limit)
        {
            for (var y = limit; y >= 0; y--)
            {
                if (stage.IsSolid(x, y))
                    return y + 1;
            }

            return 0;
        }

        private static bool CanStand(StageData stage, Vector2Int cell)
        {
            if (cell.y < 0 || cell.x >= stage.Width)
                return false;

            var here = stage[cell.x, cell.y];
            var above = stage[cell.x, cell.y + 1];
            return !stage.IsSolid(cell.x, cell.y) && here != StageData.Platform && here != StageData.Spikes &&
                   !stage.IsSolid(cell.x, cell.y + 1) && above != StageData.Platform &&
                   stage.IsStandable(cell.x, cell.y - 1);
        }
    }
}
