using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class SpeedLevelTests
    {
        GameBalanceSO balance;

        [SetUp]
        public void SetUp()
        {
            balance = ScriptableObject.CreateInstance<GameBalanceSO>();
            balance.speedLevelSeconds = new[] { 20f, 45f };
            balance.tempoPerLevel = 0.03f;
            balance.worldSpeedPerLevel = 0.5f;
            balance.feverWorldSpeed = 1.5f;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(balance);

        [TestCase(0f, 0)]
        [TestCase(19.9f, 0)]
        [TestCase(20f, 1)]
        [TestCase(45f, 2)]
        [TestCase(9999f, 2)]
        public void LevelFollowsTheRunTime(float seconds, int expected) =>
            Assert.AreEqual(expected, new DifficultyDirector(balance).SpeedLevel(seconds));

        [Test]
        public void TempoAndBackgroundRiseWithTheLevel()
        {
            Assert.AreEqual(1f, WorldSpeed.TempoAt(balance, 0));
            Assert.AreEqual(1.06f, WorldSpeed.TempoAt(balance, 2), 1e-5f);
            Assert.AreEqual(1f, WorldSpeed.CruiseAt(balance, 0, false));
            Assert.AreEqual(2f, WorldSpeed.CruiseAt(balance, 2, false));
            Assert.AreEqual(3f, WorldSpeed.CruiseAt(balance, 2, true));
        }

        [TestCase(0, false, 0)]
        [TestCase(1, false, 1)]
        [TestCase(2, false, 1)]
        [TestCase(3, false, 2)]
        [TestCase(4, false, 2)]
        [TestCase(0, true, 3)]
        [TestCase(4, true, 3)]
        public void MusicLayerFollowsLevelAndFever(int level, bool fever, int expected) =>
            Assert.AreEqual(expected, MusicPlayer.LayerFor(level, fever));
    }
}
