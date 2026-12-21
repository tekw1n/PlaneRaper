using System.Collections.Generic;
using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class HoldTimerTests
    {
        const float Step = 0.01f;

        static List<float> ShotTimes(HoldTimer timer)
        {
            var times = new List<float>();
            for (float t = Step; timer.IsHolding; t += Step)
                if (timer.Tick(Step)) times.Add(t);
            return times;
        }

        [Test]
        public void SpreadsShotsOverThePause()
        {
            var timer = new HoldTimer();
            timer.Reset(1.8f, 2);
            var times = ShotTimes(timer);
            Assert.AreEqual(2, times.Count);
            Assert.AreEqual(0.6f, times[0], 0.02f);
            Assert.AreEqual(1.2f, times[1], 0.02f);
        }

        [Test]
        public void EndsAfterThePause()
        {
            var timer = new HoldTimer();
            timer.Reset(1f, 1);
            Assert.IsTrue(timer.IsHolding);
            timer.Tick(1f);
            Assert.IsFalse(timer.IsHolding);
        }

        // Pooled enemies reuse the timer.
        [Test]
        public void ResetStartsANewPause()
        {
            var timer = new HoldTimer();
            timer.Reset(1f, 2);
            ShotTimes(timer);
            timer.Reset(1f, 2);
            Assert.IsTrue(timer.IsHolding);
            Assert.AreEqual(2, ShotTimes(timer).Count);
        }

        [Test]
        public void NoPauseAndNoShotsByDefault()
        {
            var timer = new HoldTimer();
            Assert.IsFalse(timer.IsHolding);
            timer.Reset(1f, 0);
            Assert.IsEmpty(ShotTimes(timer));
        }
    }
}
