using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class SfxPlayerTests
    {
        [Test]
        public void PitchClimbsWithTheComboAndStopsAtTheCap()
        {
            Assert.AreEqual(1f, SfxPlayer.PitchFor(0));
            Assert.AreEqual(1f, SfxPlayer.PitchFor(1));
            Assert.Greater(SfxPlayer.PitchFor(10), SfxPlayer.PitchFor(5));

            for (int combo = 1; combo < 300; combo++) Assert.GreaterOrEqual(SfxPlayer.PitchFor(combo), SfxPlayer.PitchFor(combo - 1));

            Assert.AreEqual(1.5f, SfxPlayer.PitchFor(21), 0.01f);
            Assert.AreEqual(SfxPlayer.PitchFor(21), SfxPlayer.PitchFor(1000));
        }
    }
}
