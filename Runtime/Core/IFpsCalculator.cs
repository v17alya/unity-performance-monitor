namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Calculates FPS snapshots on a fixed update interval.
    /// </summary>
    public interface IFpsCalculator
    {
        /// <summary>
        /// Latest cached snapshot.
        /// </summary>
        FpsSnapshot Current { get; }

        /// <summary>
        /// Updates internal state. Returns true when a new snapshot is produced.
        /// </summary>
        /// <param name="deltaTime">Time since the last update in seconds.</param>
        /// <param name="snapshot">Latest snapshot (cached or newly produced).</param>
        /// <returns>True when a new snapshot is produced.</returns>
        bool Update(float deltaTime, out FpsSnapshot snapshot);

        /// <summary>
        /// Forces snapshot calculation from accumulated data.
        /// </summary>
        /// <returns>The latest snapshot after forcing a calculation.</returns>
        FpsSnapshot ForceUpdate();

        /// <summary>
        /// Clears accumulated state and snapshots.
        /// </summary>
        void Reset();
    }
}
