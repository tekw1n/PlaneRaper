using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class RunScoreTests
    {
        GameBalanceSO balance;
        RunScore run;

        [SetUp]
        public void SetUp()
        {
            balance = ScriptableObject.CreateInstance<GameBalanceSO>();
            run = new RunScore(balance);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(balance);

        int ScoreOfNextKill(int score = 100)
        {
            int before = run.Score;
            run.AddKill(score, 1);
            return run.Score - before;
        }

        void KillUntil(int combo)
        {
            while (run.Combo < combo) run.AddKill(100, 1);
        }

        [TestCase(1, 100)]
        [TestCase(9, 100)]
        [TestCase(10, 105)]
        [TestCase(19, 105)]
        [TestCase(20, 110)]
        [TestCase(29, 110)]
        [TestCase(30, 115)]
        [TestCase(200, 115)]
        public void ComboRaisesScoreInCappedSteps(int combo, int expected)
        {
            KillUntil(combo - 1);
            Assert.AreEqual(expected, ScoreOfNextKill());
        }

        [Test]
        public void CosmicBonusIsPaidOncePerChain()
        {
            KillUntil(balance.cosmicCombo - 1);
            Assert.AreEqual(115 + balance.cosmicScoreBonus, ScoreOfNextKill());
            Assert.AreEqual(115, ScoreOfNextKill());

            run.BreakCombo();
            KillUntil(balance.cosmicCombo - 1);
            Assert.AreEqual(115 + balance.cosmicScoreBonus, ScoreOfNextKill());
        }

        [Test]
        public void ComboEndsWhenTheWindowPasses()
        {
            KillUntil(5);
            run.Tick(balance.comboWindowSeconds * 0.9f);
            Assert.AreEqual(5, run.Combo);
            run.Tick(balance.comboWindowSeconds * 0.2f);
            Assert.AreEqual(0, run.Combo);
        }

        [Test]
        public void KillRefreshesTheWindow()
        {
            run.AddKill(100, 1);
            run.Tick(balance.comboWindowSeconds * 0.9f);
            run.AddKill(100, 1);
            Assert.AreEqual(1f, run.ComboTimeNormalized, 0.001f);
            run.Tick(balance.comboWindowSeconds * 0.9f);
            Assert.AreEqual(2, run.Combo);
        }

        [Test]
        public void BreakKeepsScoreAndCredits()
        {
            KillUntil(3);
            run.BreakCombo();
            Assert.AreEqual(0, run.Combo);
            Assert.AreEqual(300, run.Score);
            Assert.AreEqual(3, run.Credits);
        }

        [Test]
        public void SummaryKeepsTheBestComboAndEveryKill()
        {
            KillUntil(7);
            run.BreakCombo();
            KillUntil(3);
            Assert.AreEqual(7, run.BestCombo);
            Assert.AreEqual(10, run.Kills);

            run.End();
            run.AddKill(100, 1);
            Assert.AreEqual(10, run.Kills);
        }

        [Test]
        public void MultiplierDoublesScoreCreditsAndCosmicBonus()
        {
            run.AddKill(150, 3, 2);
            Assert.AreEqual(300, run.Score);
            Assert.AreEqual(6, run.Credits);

            KillUntil(balance.cosmicCombo - 1);
            int before = run.Score;
            run.AddKill(100, 1, 2);
            Assert.AreEqual(2 * (115 + balance.cosmicScoreBonus), run.Score - before);
        }

        [Test]
        public void NothingCountsAfterTheRunEnds()
        {
            Assert.IsTrue(run.AddKill(100, 1));
            run.End();
            Assert.IsFalse(run.AddKill(100, 1));
            Assert.AreEqual(100, run.Score);
            Assert.AreEqual(1, run.Credits);
        }

        [Test]
        public void NearMissPaysAFlatBonusAndLeavesTheComboAlone()
        {
            KillUntil(30);
            run.Tick(balance.comboWindowSeconds / 2f);
            int before = run.Score;
            Assert.IsTrue(run.AddNearMiss());
            Assert.AreEqual(balance.nearMissScore, run.Score - before);
            Assert.AreEqual(1, run.NearMisses);
            Assert.AreEqual(30, run.Combo);
            Assert.AreEqual(0.5f, run.ComboTimeNormalized, 0.001f);

            run.End();
            Assert.IsFalse(run.AddNearMiss());
            Assert.AreEqual(1, run.NearMisses);
            Assert.AreEqual(balance.nearMissScore, run.Score - before);
        }

        // GDD 4.1 table. A missing field would silently fall back to its default.
        [TestCase("Scout", 100, 1)]
        [TestCase("Weaver", 150, 2)]
        [TestCase("Striker", 200, 2)]
        [TestCase("Shooter", 300, 3)]
        [TestCase("Reactor", 250, 3)]
        public void EnemyValuesMatchTheDesign(string enemy, int score, int credits)
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyDataSO>($"Assets/Data/Enemies/{enemy}.asset");
            Assert.AreEqual(score, data.score);
            Assert.AreEqual(credits, data.credits);
        }

        [TestCase(0, 9, null)]
        [TestCase(9, 10, "GREAT!")]
        [TestCase(10, 11, null)]
        [TestCase(9, 11, "GREAT!")]
        [TestCase(24, 25, "UNSTOPPABLE!")]
        [TestCase(49, 50, "COSMIC!")]
        [TestCase(74, 75, "BEYOND LIMIT!")]
        [TestCase(30, 0, null)]
        public void MessagesFollowTheThresholds(int before, int after, string expected)
        {
            Assert.AreEqual(expected, HudView.MessageFor(before, after));
        }
    }
}
