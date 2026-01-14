using System;

namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Monitors sustained low FPS and raises a threshold event.
    /// </summary>
    public interface IFpsThresholdMonitor
    {
        /// <summary>
        /// Whether monitoring is active.
        /// </summary>
        bool Enabled { get; set; }

        /// <summary>
        /// True once the threshold condition has been reached.
        /// </summary>
        bool IsLimitReached { get; }

        /// <summary>
        /// Raised when FPS stays below the threshold for the required duration.
        /// </summary>
        event Action ThresholdReached;

        /// <summary>
        /// Updates threshold state from the latest FPS value.
        /// </summary>
        /// <param name="deltaTime">Time since the last update in seconds.</param>
        /// <param name="currentFps">Latest FPS value.</param>
        void Update(float deltaTime, float currentFps);

        /// <summary>
        /// Resets internal counters and state.
        /// </summary>
        void Reset();
    }
}
