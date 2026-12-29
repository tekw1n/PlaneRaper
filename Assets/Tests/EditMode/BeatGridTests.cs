using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class BeatGridTests
    {
        const double Tolerance = 1e-6;

        [TestCase(0.0, 1, 1.0, 0.0)] // on the line
        [TestCase(0.3, 1, 1.0, 0.0)] // on the line, despite rounding errors
        [TestCase(0.34, 1, 1.0, 0.06)]
        [TestCase(0.34, 4, 1.0, 0.06)]
        [TestCase(0.41, 4, 1.0, 0.39)]
        [TestCase(0.05, 1, 1.25, 0.04)] // a faster song gets there sooner
        public void DelayReachesTheNextLine(double song, int sixteenths, double tempo, double expected) =>
            Assert.AreEqual(expected, BeatGrid.DelayToNext(song, sixteenths, tempo), Tolerance);

        [Test]
        public void NearestIgnoresRoundingAroundTheLine()
        {
            Assert.AreEqual(16, BeatGrid.Nearest(1.6 - 1e-4));
            Assert.AreEqual(16, BeatGrid.Nearest(1.6 + 1e-4));
            Assert.AreEqual(0, BeatGrid.Nearest(-1e-4)); // the loop has just started over
        }

        [Test]
        public void IndexChangesOnTheLine()
        {
            Assert.AreEqual(0, BeatGrid.IndexAt(1.59, BeatGrid.SixteenthsPerBar));
            Assert.AreEqual(1, BeatGrid.IndexAt(1.6, BeatGrid.SixteenthsPerBar));
            Assert.AreEqual(3, BeatGrid.IndexAt(0.3, 1));
        }

        [TestCase(2, 0.2, 1.0)]
        [TestCase(1, 0.1, 1.0)]
        [TestCase(2, 0.2, 1.12)]
        public void ABurstWithFrameJitterSoundsEven(int sixteenths, double interval, double tempo)
        {
            const double clockOffset = 50.0; // audio clock against song position
            double previous = 0.0;
            for (int shot = 0; shot < 200; shot++)
            {
                double jitter = shot % 3 * 0.008;
                double song = 0.03 + shot * interval + jitter * tempo;
                double now = clockOffset + song / tempo;
                double at = BeatGrid.NextShotTime(now, previous, sixteenths, song, tempo);

                Assert.GreaterOrEqual(at, now - Tolerance);
                Assert.Less(at, now + 0.21 / tempo);
                if (shot > 0) Assert.AreEqual(interval / tempo, at - previous, Tolerance, $"shot {shot}");
                previous = at;
            }
        }

        [Test]
        public void ANewBurstStartsOnTheNextLine() =>
            Assert.AreEqual(10.06, BeatGrid.NextShotTime(10.0, 4.0, 2, 0.34, 1.0), Tolerance);

        [Test]
        public void TheTempoChangeOfALevelKeepsTheGrid()
        {
            // The last shot was planned at the old tempo, the next one still lands on a line.
            double at = BeatGrid.NextShotTime(10.0, 9.85, 2, 0.34, 1.03);
            double song = 0.34 + (at - 10.0) * 1.03;
            Assert.AreEqual(0.0, BeatGrid.DelayToNext(song, 1, 1.0), 1e-4);
        }
    }
}
