using System;

namespace PlaneRaper
{
    // Beat arithmetic for MusicPlayer and SfxPlayer. Pure logic. "Song seconds" is the position in the clip at its own tempo;
    // delays are real seconds, so they get shorter when the music plays faster.
    public static class BeatGrid
    {
        public const double SixteenthSeconds = 0.1; // 150 BPM, the tempo of every clip made by Tools/build_music.py
        public const int SixteenthsPerBeat = 4;
        public const int SixteenthsPerBar = 16;

        const double Tolerance = 1e-6; // a position on the line counts as on the line

        public static int IndexAt(double songSeconds, int sixteenths) =>
            (int)Math.Floor(songSeconds / (sixteenths * SixteenthSeconds) + Tolerance);

        /// <returns>The sixteenth a scheduled sound belongs to, also when rounding puts it slightly before the line.</returns>
        public static int Nearest(double songSeconds) => Math.Max(0, (int)Math.Round(songSeconds / SixteenthSeconds));

        /// <returns>Real seconds until the next grid line, 0 on the line itself.</returns>
        public static double DelayToNext(double songSeconds, int sixteenths, double tempo)
        {
            double unit = sixteenths * SixteenthSeconds;
            return Math.Max(0.0, Math.Ceiling(songSeconds / unit - Tolerance) * unit - songSeconds) / tempo;
        }

        /// <summary>
        /// Start of the next shot sound. Shots come a frame early or late, so a steady burst follows its own rhythm on the grid
        /// instead of rounding every shot for itself. All times are on the audio clock.
        /// </summary>
        /// <param name="previous">Start of the last shot sound.</param>
        /// <param name="sixteenths">Grid steps between two shots.</param>
        public static double NextShotTime(double now, double previous, int sixteenths, double songSeconds, double tempo)
        {
            double step = SixteenthSeconds / tempo;
            double toNext = DelayToNext(songSeconds, 1, tempo);
            double wanted = previous + sixteenths * step;
            if (wanted < now - step / 2 || wanted > now + 1.5 * step) return now + toNext; // a new burst

            double steps = Math.Max(0.0, Math.Round((wanted - now - toNext) / step)); // back onto the grid after a tempo change
            return now + toNext + steps * step;
        }
    }
}
