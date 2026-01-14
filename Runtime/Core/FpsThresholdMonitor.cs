using System;

namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Monitors if FPS stays below a threshold for a required duration.
    /// </summary>
    public sealed class FpsThresholdMonitor : IFpsThresholdMonitor
    {
        private readonly FpsThresholdSettings _settings;
        private float _timeUnderThresholdCounter;

        /// <summary>
        /// Whether monitoring is active.
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// True once the threshold condition has been reached.
        /// </summary>
        public bool IsLimitReached { get; private set; }

        /// <summary>
        /// Raised when FPS stays below the threshold for the required duration.
        /// </summary>
        public event Action ThresholdReached;

        /// <summary>
        /// Creates a threshold monitor configured by <paramref name="settings"/>.
        /// </summary>
        public FpsThresholdMonitor(FpsThresholdSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// Updates internal counters using the latest FPS value.
        /// </summary>
        public void Update(float deltaTime, float currentFps)
        {
            if (!Enabled || IsLimitReached)
            {
                return;
            }

            if (!IsValidDelta(deltaTime))
            {
                return;
            }

            if (currentFps < _settings.ThresholdFps)
            {
                _timeUnderThresholdCounter += deltaTime;
                if (_timeUnderThresholdCounter >= _settings.RequiredDuration)
                {
                    IsLimitReached = true;
                    ThresholdReached?.Invoke();
                }
            }
            else
            {
                _timeUnderThresholdCounter = 0f;
            }
        }

        /// <summary>
        /// Resets internal counters and clears limit state.
        /// </summary>
        public void Reset()
        {
            _timeUnderThresholdCounter = 0f;
            IsLimitReached = false;
        }

        private static bool IsValidDelta(float deltaTime)
        {
            return !(deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime));
        }
    }
}
