using System;

namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Coordinates FPS calculation and threshold monitoring.
    /// </summary>
    public sealed class FpsMonitor : IFpsMonitor, IDisposable
    {
        private readonly IFpsCalculator _calculator;
        private readonly IFpsThresholdMonitor _thresholdMonitor;
        private bool _thresholdEnabled;
        private bool _hasSnapshot;

        /// <summary>
        /// Raised when FPS stays below the threshold for the required duration.
        /// </summary>
        public event Action ThresholdReached;

        /// <summary>
        /// Latest cached snapshot from the calculator.
        /// </summary>
        public FpsSnapshot Current => _calculator.Current;

        /// <summary>
        /// True once the threshold condition has been reached.
        /// </summary>
        public bool IsThresholdLimitReached => _thresholdMonitor != null && _thresholdMonitor.IsLimitReached;

        /// <summary>
        /// Creates a monitor with an FPS calculator and optional threshold monitor.
        /// </summary>
        public FpsMonitor(IFpsCalculator calculator, IFpsThresholdMonitor thresholdMonitor)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
            _thresholdMonitor = thresholdMonitor;

            if (_thresholdMonitor != null)
            {
                _thresholdMonitor.ThresholdReached += HandleThresholdReached;
            }
        }

        /// <summary>
        /// Updates calculator and threshold state; returns true when a new snapshot is produced.
        /// </summary>
        public bool TryUpdate(float deltaTime, bool isFocused, out FpsSnapshot snapshot)
        {
            bool updated = _calculator.Update(deltaTime, out snapshot);
            if (updated)
            {
                _hasSnapshot = true;
            }
            UpdateThreshold(deltaTime, isFocused, snapshot.CurrentFps);
            return updated;
        }

        /// <summary>
        /// Forces snapshot calculation from accumulated data.
        /// </summary>
        public FpsSnapshot ForceUpdate()
        {
            FpsSnapshot snapshot = _calculator.ForceUpdate();
            if (snapshot.CurrentFps > 0 || snapshot.MedianFps > 0f || snapshot.AverageFps > 0f)
            {
                _hasSnapshot = true;
            }

            return snapshot;
        }

        /// <summary>
        /// Enables or disables threshold checks.
        /// </summary>
        public void SetThresholdEnabled(bool enabled)
        {
            _thresholdEnabled = enabled;
            if (!enabled && _thresholdMonitor != null)
            {
                _thresholdMonitor.Enabled = false;
            }
        }

        /// <summary>
        /// Resets calculator and threshold state.
        /// </summary>
        public void Reset()
        {
            _calculator.Reset();
            _thresholdMonitor?.Reset();
            _hasSnapshot = false;
        }

        /// <summary>
        /// Unsubscribes from threshold events.
        /// </summary>
        public void Dispose()
        {
            if (_thresholdMonitor != null)
            {
                _thresholdMonitor.ThresholdReached -= HandleThresholdReached;
            }
        }

        private void UpdateThreshold(float deltaTime, bool isFocused, int currentFps)
        {
            if (_thresholdMonitor == null)
            {
                return;
            }

            bool shouldEnable = _thresholdEnabled && isFocused && !_thresholdMonitor.IsLimitReached;
            _thresholdMonitor.Enabled = shouldEnable;

            if (shouldEnable && _hasSnapshot)
            {
                _thresholdMonitor.Update(deltaTime, currentFps);
            }
        }

        private void HandleThresholdReached()
        {
            ThresholdReached?.Invoke();
        }
    }
}
