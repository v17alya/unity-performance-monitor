namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Configuration for <see cref="FpsThresholdMonitor"/>.
    /// </summary>
    public readonly struct FpsThresholdSettings
    {
        /// <summary>
        /// Default FPS threshold value.
        /// </summary>
        public const float DefaultThresholdFps = 15f;

        /// <summary>
        /// Default duration in seconds that FPS must stay below the threshold.
        /// </summary>
        public const float DefaultRequiredDuration = 10f;

        /// <summary>
        /// Minimum allowed FPS threshold value.
        /// </summary>
        public const float MinThresholdFps = 1f;

        /// <summary>
        /// Minimum allowed required duration in seconds.
        /// </summary>
        public const float MinRequiredDuration = 0.1f;

        /// <summary>
        /// FPS value considered too low.
        /// </summary>
        public float ThresholdFps { get; }

        /// <summary>
        /// Time in seconds FPS must stay below the threshold.
        /// </summary>
        public float RequiredDuration { get; }

        /// <summary>
        /// Creates validated settings with clamped values.
        /// </summary>
        public FpsThresholdSettings(float thresholdFps, float requiredDuration)
        {
            ThresholdFps = ValidateThreshold(thresholdFps);
            RequiredDuration = ValidateDuration(requiredDuration);
        }

        /// <summary>
        /// Default settings instance.
        /// </summary>
        public static FpsThresholdSettings Default =>
            new FpsThresholdSettings(DefaultThresholdFps, DefaultRequiredDuration);

        private static float ValidateThreshold(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < MinThresholdFps)
            {
                return DefaultThresholdFps;
            }

            return value;
        }

        private static float ValidateDuration(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value) || value < MinRequiredDuration)
            {
                return DefaultRequiredDuration;
            }

            return value;
        }
    }
}
