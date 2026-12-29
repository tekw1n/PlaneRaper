using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class SfxPlayerTests
    {
        [Test]
        public void KillNoteClimbsWithTheComboAndStopsAtTheCap()
        {
            Assert.AreEqual(0, SfxPlayer.DegreeFor(0));
            Assert.AreEqual(0, SfxPlayer.DegreeFor(2));
            Assert.AreEqual(1, SfxPlayer.DegreeFor(3));

            for (int combo = 1; combo < 300; combo++) Assert.GreaterOrEqual(SfxPlayer.DegreeFor(combo), SfxPlayer.DegreeFor(combo - 1));

            Assert.AreEqual(Harmony.Degrees - 1, SfxPlayer.DegreeFor(15));
            Assert.AreEqual(SfxPlayer.DegreeFor(15), SfxPlayer.DegreeFor(1000));
        }

        [Test]
        public void FeverFireRunsUpTheChordAndNormalFireRepeatsItsRiff()
        {
            CollectionAssert.AreEqual(new[] { 2, 3, 4, 5, 2 }, new[] { Shot(0, true), Shot(1, true), Shot(2, true), Shot(3, true), Shot(4, true) });
            CollectionAssert.AreEqual(new[] { 2, 1, 3, 1, 2 }, new[] { Shot(0, false), Shot(2, false), Shot(4, false), Shot(6, false), Shot(8, false) });
        }

        static int Shot(int sixteenth, bool fever) => SfxPlayer.ShotDegreeFor(sixteenth, fever);
    }
}
