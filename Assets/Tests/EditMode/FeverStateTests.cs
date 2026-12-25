using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class FeverStateTests
    {
        GameBalanceSO balance;
        FeverState fever;

        [SetUp]
        public void SetUp()
        {
            balance = ScriptableObject.CreateInstance<GameBalanceSO>();
            balance.feverPointsPerKill = 2;
            balance.feverMaxComboPoints = 2;
            fever = new FeverState(balance);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(balance);

        int KillsToFever(int combo)
        {
            int kills = 1;
            while (!fever.AddKill(combo)) kills++;
            return kills;
        }

        [TestCase(1, 50)]
        [TestCase(9, 50)]
        [TestCase(10, 34)]
        [TestCase(20, 25)]
        [TestCase(500, 25)]
        public void ComboFillsFasterUpToACap(int combo, int kills) => Assert.AreEqual(kills, KillsToFever(combo));

        [Test]
        public void BarShowsChargeThenRemainingTime()
        {
            fever.AddKill(1);
            Assert.AreEqual(0.02f, fever.BarNormalized, 0.0001f);

            KillsToFever(1);
            Assert.AreEqual(1f, fever.BarNormalized, 0.0001f);
            fever.Tick(balance.feverDurationSeconds / 2f);
            Assert.AreEqual(0.5f, fever.BarNormalized, 0.0001f);
        }

        [Test]
        public void KillsDuringFeverDoNotChargeTheNextOne()
        {
            KillsToFever(20);
            for (int i = 0; i < 100; i++) Assert.IsFalse(fever.AddKill(100));

            fever.Tick(balance.feverDurationSeconds);
            Assert.IsFalse(fever.IsActive);
            Assert.AreEqual(0f, fever.BarNormalized);
            Assert.AreEqual(25, KillsToFever(20));
        }

        [Test]
        public void NearMissFillsTheBarButNotDuringFever()
        {
            balance.feverPointsPerNearMiss = 50;
            Assert.IsFalse(fever.AddNearMiss());
            Assert.AreEqual(0.5f, fever.BarNormalized, 0.0001f);
            Assert.IsTrue(fever.AddNearMiss());

            Assert.IsFalse(fever.AddNearMiss());
            fever.Tick(balance.feverDurationSeconds);
            Assert.AreEqual(0f, fever.BarNormalized);
        }

        [Test]
        public void LastsForItsDuration()
        {
            Assert.IsFalse(fever.IsActive);
            KillsToFever(20);
            fever.Tick(balance.feverDurationSeconds - 0.01f);
            Assert.IsTrue(fever.IsActive);
            fever.Tick(0.02f);
            Assert.IsFalse(fever.IsActive);
        }
    }
}
