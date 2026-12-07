using System;
using NUnit.Framework;
using UnityEngine;

namespace PixelDash.Tests
{
    public class StageDataTests
    {
        private const string Small = "title: Test\ntheme: 2\n---\n\n..o\nP.G\n###\n";

        [Test]
        public void Parse_ReadsHeaderAndMapWithBottomRowAtZero()
        {
            var stage = StageData.Parse(Small);

            Assert.That(stage.Title, Is.EqualTo("Test"));
            Assert.That(stage.Theme, Is.EqualTo(2));
            Assert.That(stage.Width, Is.EqualTo(3));
            Assert.That(stage.Height, Is.EqualTo(4), "A blank line inside the map is a row of sky.");
            Assert.That(stage[0, 0], Is.EqualTo(StageData.Ground));
            Assert.That(stage[2, 2], Is.EqualTo(StageData.Coin));
            Assert.That(stage.PlayerStartCell, Is.EqualTo(new Vector2Int(0, 1)));
            Assert.That(stage.GoalCell, Is.EqualTo(new Vector2Int(2, 1)));
        }

        [Test]
        public void Parse_PadsShortRowsAndTreatsOutsideAsEmpty()
        {
            var stage = StageData.Parse("---\nP....G\n#\n");

            Assert.That(stage.Width, Is.EqualTo(6));
            Assert.That(stage[5, 0], Is.EqualTo(StageData.Empty));
            Assert.That(stage[-1, 0], Is.EqualTo(StageData.Empty));
            Assert.That(stage[0, 99], Is.EqualTo(StageData.Empty));
        }

        [Test]
        public void Parse_AcceptsWindowsLineEndings()
        {
            Assert.That(StageData.Parse(Small.Replace("\n", "\r\n")).Height, Is.EqualTo(4));
        }

        [TestCase("---\n..G\n###\n", "player start")]
        [TestCase("---\nP..\n###\n", "goal")]
        [TestCase("---\nPPG\n###\n", "More than one player")]
        [TestCase("---\nP?G\n###\n", "Unknown tile '?'")]
        [TestCase("title Test\n---\nP.G\n", "key: value")]
        [TestCase("theme: two\n---\nP.G\n", "theme")]
        [TestCase("title: Empty\n---\n\n", "no map")]
        public void Parse_RejectsBrokenStages(string text, string expected)
        {
            var exception = Assert.Throws<FormatException>(() => StageData.Parse(text));
            Assert.That(exception.Message, Does.Contain(expected));
        }

        [Test]
        public void IsStandable_IncludesPlatformsButIsSolidDoesNot()
        {
            var stage = StageData.Parse("---\nP=BG\n####\n");

            Assert.That(stage.IsStandable(1, 1), Is.True);
            Assert.That(stage.IsSolid(1, 1), Is.False);
            Assert.That(stage.IsSolid(2, 1), Is.True);
        }
    }
}
