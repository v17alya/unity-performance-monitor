namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Configuration for <see cref="FpsCalculator"/>.
    /// </summary>
    public readonly struct FpsCalculatorSettings
    {
        /// <summary>
        /// Default update interval in seconds.
        /// </summary>
        public const float DefaultUpdateInterval = 0.5f;

        /// <summary>
        /// Default median learn rate.
        /// </summary>
        public const float DefaultMedianLearnRate = 0.05f;

        /// <summary>
        /// Default average smoothing value.
        /// </summary>
        public const float DefaultAverageSmoothing = 0.1f;

        /// <summary>
        /// Minimum allowed update interval in seconds.
        /// </summary>
        public const float MinUpdateInterval = 0.05f;

        /// <summary>
        /// Interval between snapshot updates in seconds.
        /// </summary>
        public float UpdateInterval { get; }

        /// <summary>
        /// Smoothing factor for median tracking.
        /// </summary>
        public float MedianLearnRate { get; }

        /// <summary>
        /// Smoothing factor for average tracking.
        /// </summary>
        public float AverageSmoothing { get; }

        /// <summary>
        /// Creates validated settings with clamped values.
        /// </summary>
        public FpsCalculatorSettings(float updateInterval, float medianLearnRate, float averageSmoothing)
        {
            UpdateInterval = ValidateUpdateInterval(updateInterval);
            MedianLearnRate = Clamp01(medianLearnRate, DefaultMedianLearnRate);
            AverageSmoothing = Clamp01(averageSmoothing, DefaultAverageSmoothing);
        }

        /// <summary>
        /// Default settings instance.
        /// </summary>
        public static FpsCalculatorSettings Default =>
            new FpsCalculatorSettings(DefaultUpdateInterval, DefaultMedianLearnRate, DefaultAverageSmoothing);

        private static float ValidateUpdateInterval(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < MinUpdateInterval)
            {
                return DefaultUpdateInterval;
            }

            return value;
        }

        private static float Clamp01(float value, float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return fallback;
            }

            if (value < 0f)
            {
                return 0f;
            }

            if (value > 1f)
            {
                return 1f;
            }

            return value;
        }
    }
}
