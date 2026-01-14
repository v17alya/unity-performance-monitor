namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Immutable FPS metrics snapshot.
    /// </summary>
    public readonly struct FpsSnapshot
    {
        /// <summary>
        /// Empty snapshot with zeroed values.
        /// </summary>
        public static readonly FpsSnapshot Empty = new FpsSnapshot(0, 0f, 0f);

        /// <summary>
        /// Latest FPS value from the last update interval.
        /// </summary>
        public int CurrentFps { get; }

        /// <summary>
        /// Smoothed median FPS value.
        /// </summary>
        public float MedianFps { get; }

        /// <summary>
        /// Smoothed average FPS value.
        /// </summary>
        public float AverageFps { get; }

        /// <summary>
        /// Creates a snapshot with current, median, and average FPS values.
        /// </summary>
        public FpsSnapshot(int currentFps, float medianFps, float averageFps)
        {
            CurrentFps = currentFps;
            MedianFps = medianFps;
            AverageFps = averageFps;
        }
    }
}
