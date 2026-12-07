using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PixelDash.Tests
{
    public class GameplayTests
    {
        private static IEnumerator LoadGame(System.Action<Game> found)
        {
            yield return SceneManager.LoadSceneAsync("Main");

            // Start() runs on the frame after loading.
            Game game = null;
            for (var frame = 0; frame < 30 && (game == null || game.CurrentStage == null); frame++)
            {
                yield return null;
                game = Object.FindAnyObjectByType<Game>();
            }

            Assert.That(game, Is.Not.Null, "The main scene should contain the game.");
            found(game);
        }

        [UnityTest]
        public IEnumerator Title_ShowsTheFirstStageWithoutRunning()
        {
            Game game = null;
            yield return LoadGame(g => game = g);

            var player = game.CurrentStage.Player;
            var startX = player.transform.position.x;
            Screenshots.Save("01-title");

            yield return new WaitForSeconds(0.5f);

            Assert.That(game.IsPlaying, Is.False);
            Assert.That(player.transform.position.x, Is.EqualTo(startX).Within(0.01f), "Nobody runs on the title screen.");
        }

        [UnityTest]
        public IEnumerator StartNewGame_IntroThenTheRunnerRuns()
        {
            Game game = null;
            yield return LoadGame(g => game = g);

            game.StartNewGame();
            yield return null;
            Screenshots.Save("02-intro");

            yield return new WaitForSeconds(1.4f);
            Assert.That(game.IsPlaying, Is.True, "The stage should start after the intro.");

            var player = game.CurrentStage.Player;
            var startX = player.transform.position.x;
            yield return new WaitForSeconds(1.5f);
            Screenshots.Save("03-running");

            Assert.That(player.transform.position.x - startX, Is.GreaterThan(PlayerTuning.RunSpeed * 1.5f * 0.7f), "The runner should run on its own.");
            Assert.That(player.transform.position.y, Is.GreaterThan(1.5f), "The runner should stand on the ground.");
        }
    }
}
