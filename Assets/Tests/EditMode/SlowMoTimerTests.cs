using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class SlowMoTimerTests
    {
        const float Max = 1.5f;
        const float Cooldown = 4f;

        static SlowMoTimer Armed()
        {
            var timer = new SlowMoTimer(Max, Cooldown);
            timer.Tick(true, 0.016f);
            return timer;
        }

        [Test]
        public void LiftingFingerStartsSlowMo()
        {
            var timer = Armed();
            timer.Tick(false, 0.016f);
            Assert.IsTrue(timer.IsActive);
        }

        [Test]
        public void NoSlowMoWithoutPriorTouch()
        {
            var timer = new SlowMoTimer(Max, Cooldown);
            timer.Tick(false, 0.016f);
            Assert.IsFalse(timer.IsActive);
        }

        [Test]
        public void EndsAfterMaxRealSecondsAndStartsCooldown()
        {
            var timer = Armed();
            timer.Tick(false, 0.016f);
            timer.Tick(false, Max + 0.1f);
            Assert.IsFalse(timer.IsActive);
            Assert.AreEqual(1f, timer.CooldownNormalized, 0.001f);
        }

        [Test]
        public void TouchingAgainEndsItEarlyAndStartsCooldown()
        {
            var timer = Armed();
            timer.Tick(false, 0.016f);
            timer.Tick(true, 0.1f);
            Assert.IsFalse(timer.IsActive);
            Assert.AreEqual(1f, timer.CooldownNormalized, 0.001f);
        }

        [Test]
        public void LiftDuringCooldownDoesNothingUntilCooldownEnds()
        {
            var timer = Armed();
            timer.Tick(false, 0.016f);
            timer.Tick(true, 0.1f); // ends early, cooldown starts
            timer.Tick(false, 1f);  // lift while cooling down
            Assert.IsFalse(timer.IsActive);

            timer.Tick(true, Cooldown);
            timer.Tick(false, 0.016f); // fresh lift after the cooldown has elapsed
            Assert.IsTrue(timer.IsActive);
        }

        [Test]
        public void DisarmBlocksTheNextRelease()
        {
            var timer = Armed();
            timer.Disarm();
            timer.Tick(false, 0.016f);
            Assert.IsFalse(timer.IsActive);
        }
    }
}
