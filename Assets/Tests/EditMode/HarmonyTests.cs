using NUnit.Framework;

namespace PlaneRaper.Tests
{
    public class HarmonyTests
    {
        const int Bar = BeatGrid.SixteenthsPerBar;

        [Test]
        public void NotesFollowTheChordOfTheBar()
        {
            Assert.AreEqual(1f, Harmony.PitchFor(0, 2)); // E flat
            Assert.AreEqual(Harmony.PitchFor(0, 3), Harmony.PitchFor(4 * Bar - 1, 3)); // still E flat
            Assert.AreEqual(5f, Semitones(Harmony.PitchFor(4 * Bar, 3)), 0.001f); // A flat
            Assert.AreEqual(2f, Semitones(Harmony.PitchFor(16 * Bar, 2)), 0.001f); // F minor
        }

        [Test]
        public void TableCoversTheSongAndStartsOverWithTheLoop()
        {
            const int songBars = 56; // length of the clips in Assets/Audio/Music
            for (int bar = 0; bar < songBars; bar++)
                Assert.AreEqual(Harmony.PitchFor(bar * Bar, 3), Harmony.PitchFor((bar + songBars) * Bar, 3), $"bar {bar}");
            Assert.AreNotEqual(Harmony.PitchFor((songBars - 3) * Bar, 3), Harmony.PitchFor(songBars * Bar, 3));
        }

        [Test]
        public void EveryChordClimbsAndStopsAtTheTopStep()
        {
            foreach (int bar in new[] { 0, 4, 16 })
            {
                for (int degree = 1; degree < Harmony.Degrees; degree++)
                    Assert.Greater(Harmony.PitchFor(bar * Bar, degree), Harmony.PitchFor(bar * Bar, degree - 1));
                Assert.AreEqual(Harmony.PitchFor(bar * Bar, Harmony.Degrees - 1), Harmony.PitchFor(bar * Bar, 1000));
            }
        }

        [Test]
        public void JinglesMoveToTheMajorChordThatFits()
        {
            Assert.AreEqual(1f, Harmony.JinglePitchFor(0));
            Assert.AreEqual(5f, Semitones(Harmony.JinglePitchFor(4 * Bar)), 0.001f);
            Assert.AreEqual(5f, Semitones(Harmony.JinglePitchFor(16 * Bar)), 0.001f);
        }

        static float Semitones(float pitch) => 12f * UnityEngine.Mathf.Log(pitch, 2f);
    }
}
