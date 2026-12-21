using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class DifficultyDirectorTests
    {
        GameBalanceSO balance;
        DifficultyDirector director;

        [SetUp]
        public void SetUp()
        {
            balance = ScriptableObject.CreateInstance<GameBalanceSO>();
            director = new DifficultyDirector(balance);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(balance);

        static WavePatternSO Pattern(float minRunSeconds)
        {
            var pattern = ScriptableObject.CreateInstance<WavePatternSO>();
            pattern.minRunSeconds = minRunSeconds;
            return pattern;
        }

        [Test]
        public void StartsAtBaseValues()
        {
            Assert.AreEqual(balance.waveGapStartSeconds, director.WaveGap(0f), 0.001f);
            Assert.AreEqual(1f, director.SpeedMultiplier(0f), 0.001f);
        }

        [Test]
        public void StopsAtTheCaps()
        {
            float late = balance.difficultyRampSeconds * 10f;
            Assert.AreEqual(balance.waveGapEndSeconds, director.WaveGap(late), 0.001f);
            Assert.AreEqual(balance.maxEnemySpeedMultiplier, director.SpeedMultiplier(late), 0.001f);
        }

        [Test]
        public void NeverGetsEasierOverTime()
        {
            for (float t = 0f; t < balance.difficultyRampSeconds * 1.5f; t += 5f)
            {
                Assert.LessOrEqual(director.WaveGap(t + 5f), director.WaveGap(t));
                Assert.GreaterOrEqual(director.SpeedMultiplier(t + 5f), director.SpeedMultiplier(t));
            }
        }

        // GDD 4.4: a longer gap would drop the combo without a player mistake.
        [Test]
        public void WaveGapStaysBelowTheComboWindow()
        {
            Assert.Less(director.WaveGap(0f), balance.comboWindowSeconds);
        }

        [Test]
        public void DoesNotRepeatThePreviousPattern()
        {
            var patterns = new[] { Pattern(0f), Pattern(0f), Pattern(0f) };
            WavePatternSO previous = null;
            for (int i = 0; i < 30; i++)
            {
                var next = director.NextPattern(patterns, 0f, i % 11 / 10f); // covers 0 and 1
                Assert.IsNotNull(next);
                Assert.AreNotSame(previous, next);
                previous = next;
            }
        }

        [Test]
        public void LockedPatternIsNotPicked()
        {
            var open = Pattern(0f);
            var patterns = new[] { open, Pattern(30f) };
            Assert.AreSame(open, director.NextPattern(patterns, 29f, 1f));
            Assert.AreSame(patterns[1], director.NextPattern(patterns, 30f, 1f));
        }

        [Test]
        public void OnlyUnlockedPatternMayRepeat()
        {
            var patterns = new[] { Pattern(0f), Pattern(30f) };
            Assert.AreSame(patterns[0], director.NextPattern(patterns, 0f, 0.5f));
            Assert.AreSame(patterns[0], director.NextPattern(patterns, 0f, 0.5f));
        }

        [Test]
        public void ReturnsNullWhenNothingIsUnlocked()
        {
            Assert.IsNull(director.NextPattern(new[] { Pattern(30f) }, 0f, 0f));
        }
    }
}
