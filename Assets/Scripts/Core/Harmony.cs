using System;

namespace PlaneRaper
{
    // GDD 8.2: the chords of the run music, so that shots and kills play notes of the bar that is sounding. Pure logic.
    // Same table as CHORDS in Tools/build_music.py; replace both together with the music.
    public static class Harmony
    {
        public const int Degrees = 6;

        const string Chords = "EEEEAAAAEEEEAAAAFAEEFAEEEEEEAAAAEEEEAAAAFAEEFAEEFAEEFAEE"; // a bar each: E flat, A flat, F minor

        // Semitones from the key note (E flat). Neighbouring chords share a register, so a chord change never makes a leap.
        static readonly int[] EFlat = { -8, -5, 0, 4, 7, 12 };
        static readonly int[] AFlat = { -7, -3, 0, 5, 9, 12 };
        static readonly int[] FMinor = { -7, -3, 2, 5, 9, 14 };

        /// <param name="sixteenth">Position in the song.</param>
        /// <param name="degree">Step of the chord ladder, 0 (low) to 5 (high). Higher ones stay on the top step.</param>
        /// <returns>Pitch factor for a clip that sounds the key note.</returns>
        public static float PitchFor(int sixteenth, int degree)
        {
            var chord = ChordAt(sixteenth) switch { 'A' => AFlat, 'F' => FMinor, _ => EFlat };
            return Pitch(chord[Math.Min(degree, Degrees - 1)]);
        }

        /// <summary>Same for a clip that is a whole E flat major chord. Over F minor it moves to A flat, the major chord of the same notes.</summary>
        public static float JinglePitchFor(int sixteenth) => ChordAt(sixteenth) == 'E' ? 1f : Pitch(5);

        static char ChordAt(int sixteenth) => Chords[sixteenth / BeatGrid.SixteenthsPerBar % Chords.Length];

        static float Pitch(int semitones) => (float)Math.Pow(2.0, semitones / 12.0);
    }
}
