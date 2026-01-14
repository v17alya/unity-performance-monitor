using System;

namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// High-level FPS monitoring facade for calculator and threshold logic.
    /// </summary>
    public interface IFpsMonitor
    {
        /// <summary>
        /// Latest cached snapshot.
        /// </summary>
        FpsSnapshot Current { get; }

        /// <summary>
        /// True once the threshold condition has been reached.
        /// </summary>
        bool IsThresholdLimitReached { get; }

        /// <summary>
        /// Raised when FPS stays below the threshold for the required duration.
        /// </summary>
        event Action ThresholdReached;

        /// <summary>
        /// Updates state; returns true when a new snapshot is produced.
        /// </summary>
        /// <param name="deltaTime">Time since the last update in seconds.</param>
        /// <param name="isFocused">Whether the application is currently focused.</param>
        /// <param name="snapshot">Latest snapshot (cached or newly produced).</param>
        /// <returns>True when a new snapshot is produced.</returns>
        bool TryUpdate(float deltaTime, bool isFocused, out FpsSnapshot snapshot);

        /// <summary>
        /// Forces snapshot calculation from accumulated data.
        /// </summary>
        /// <returns>The latest snapshot after forcing a calculation.</returns>
        FpsSnapshot ForceUpdate();

        /// <summary>
        /// Enables or disables threshold checks.
        /// </summary>
        /// <param name="enabled">Whether threshold monitoring is enabled.</param>
        void SetThresholdEnabled(bool enabled);

        /// <summary>
        /// Resets calculator and threshold state.
        /// </summary>
        void Reset();
    }
}
