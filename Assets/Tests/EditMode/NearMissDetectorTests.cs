using NUnit.Framework;
using UnityEngine;

namespace PlaneRaper.Tests
{
    public class NearMissDetectorTests
    {
        static readonly Vector2 Far = new Vector2(0.7f, 2f), Near = new Vector2(0.7f, 0f);

        NearMissDetector detector;

        [SetUp]
        public void SetUp()
        {
            detector = new NearMissDetector();
            Reset();
        }

        void Reset() => detector.Reset(1f, new Vector2(0.78f, 0.88f), Far);

        // One character per frame: N is near the ship, P is near while the ship is protected, p is protected but far, . is far.
        int Rewards(string pass)
        {
            int rewards = 0;
            foreach (char frame in pass)
                if (detector.Tick(frame == 'N' || frame == 'P' ? Near : Far, frame == 'P' || frame == 'p', false)) rewards++;
            return rewards;
        }

        [TestCase("....", 0)]
        [TestCase("..NN", 0)] // still near: it may hit
        [TestCase("..N.", 1)]
        [TestCase(".NNNNNNNNNNNNNNNN...", 1)] // slow-motion
        [TestCase(".NN..NN..N.", 1)] // the ship comes back to the same bullet
        [TestCase(".PPP.", 0)]
        [TestCase(".PNN.", 0)] // the protection ends during the pass
        [TestCase(".NNP.", 0)] // another bullet hits during the pass
        [TestCase(".NNpp", 0)]
        [TestCase("pp.N.", 1)] // protected only before the pass
        public void PaysOnceForARiskyPass(string pass, int rewards) => Assert.AreEqual(rewards, Rewards(pass));

        [Test]
        public void PooledBulletStartsFresh()
        {
            Rewards(".N.");
            Reset();
            Assert.AreEqual(1, Rewards(".N."));

            Rewards("N"); // hit the ship: back to the pool while near
            Reset();
            Assert.AreEqual(0, Rewards("..."));
        }

        [Test]
        public void LeavingTheScreenWhileNearIsAnEscape()
        {
            Rewards("N");
            Assert.IsTrue(detector.Tick(Near, false, true));
        }

        [TestCase(-0.7f, 0f)] // straight through, no frame inside the hitbox
        [TestCase(0.3f, 0f)] // a frame inside, but no physics step
        public void SwipingThroughTheBulletPaysNothing(float x, float y)
        {
            Rewards("N");
            detector.Tick(new Vector2(x, y), false, false);
            Assert.IsFalse(detector.Tick(new Vector2(-2f, 0f), false, false));
        }

        [Test]
        public void SwipingAwayPays()
        {
            Rewards("N");
            Assert.IsTrue(detector.Tick(new Vector2(3f, 0f), false, false));
        }
    }
}
