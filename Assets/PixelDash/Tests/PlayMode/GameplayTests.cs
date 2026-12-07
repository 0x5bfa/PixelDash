using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PixelDash.Tests
{
    public class GameplayTests
    {
        [UnityTest]
        public IEnumerator MainScene_BuildsTheFirstStageAndTheRunnerRuns()
        {
            yield return SceneManager.LoadSceneAsync("Main");

            // Start() runs on the frame after loading; give the stage a moment to appear.
            Stage stage = null;
            for (var frame = 0; frame < 30 && stage == null; frame++)
            {
                yield return null;
                stage = Object.FindAnyObjectByType<Stage>();
            }

            Assert.That(stage, Is.Not.Null, "The first stage should be built when the scene starts.");
            Assert.That(stage.Player, Is.Not.Null);
            Assert.That(stage.CoinTotal, Is.GreaterThan(0));

            Screenshots.Save("01-start");
            var startX = stage.Player.transform.position.x;

            yield return new WaitForSeconds(1.5f);

            Screenshots.Save("02-running");
            var runX = stage.Player.transform.position.x;
            Assert.That(runX - startX, Is.GreaterThan(PlayerTuning.RunSpeed * 1.5f * 0.7f), "The runner should run on its own.");
            Assert.That(stage.Player.transform.position.y, Is.GreaterThan(1.5f), "The runner should stand on the ground.");
        }
    }
}
