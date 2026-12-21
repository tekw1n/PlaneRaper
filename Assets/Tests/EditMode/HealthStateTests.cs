using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class HealthStateTests
    {
        [Test]
        public void DamageReducesHealth()
        {
            var health = new HealthState(3, 0.8f);
            Assert.IsTrue(health.TryDamage(1));
            Assert.AreEqual(2, health.Current);
        }

        [Test]
        public void SecondHitIsIgnoredWhileInvulnerable()
        {
            var health = new HealthState(3, 0.8f);
            health.TryDamage(1);
            Assert.IsFalse(health.TryDamage(1));
            Assert.AreEqual(2, health.Current);
        }

        [Test]
        public void HitLandsAgainAfterInvulnerabilityEnds()
        {
            var health = new HealthState(3, 0.8f);
            health.TryDamage(1);
            health.Tick(0.5f);
            Assert.IsTrue(health.IsInvulnerable);
            health.Tick(0.4f);
            Assert.IsFalse(health.IsInvulnerable);
            Assert.IsTrue(health.TryDamage(1));
            Assert.AreEqual(1, health.Current);
        }

        [Test]
        public void DiesAtZeroAndNeverGoesNegative()
        {
            var health = new HealthState(1, 0.8f);
            health.TryDamage(5);
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(0, health.Current);
        }

        [Test]
        public void DeadIgnoresFurtherDamage()
        {
            var health = new HealthState(1, 0f);
            health.TryDamage(1);
            Assert.IsFalse(health.TryDamage(1));
        }
    }
}
