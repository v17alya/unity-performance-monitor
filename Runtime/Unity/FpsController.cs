using Gamenator.Performance.Fps;
using UnityEngine;

namespace Gamenator.Performance.Fps.Unity
{
    /// <summary>
    /// Unity-facing FPS monitor controller that drives core FPS logic.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Gamenator/Performance/FPS Controller")]
    public sealed class FpsController : MonoBehaviour
    {
        [Header("Lifecycle")]
        [SerializeField] private bool _autoUpdate = true;
        [SerializeField] private bool _dontDestroyOnLoad = true;

        [Header("Calculator Settings")]
        [SerializeField] private CalculatorSettings _calculator = new CalculatorSettings();

        [Header("Threshold Monitor Settings")]
        [SerializeField] private ThresholdSettings _threshold = new ThresholdSettings();

        private IFpsMonitor _monitor;
        private bool _isFocused;
        private bool _isUpdating;

        /// <summary>
        /// Latest cached snapshot from the monitor.
        /// </summary>
        public FpsSnapshot CurrentSnapshot => _monitor?.Current ?? FpsSnapshot.Empty;

        /// <summary>
        /// Gets a value indicating whether the FPS threshold limit has been reached.
        /// </summary>
        public bool IsThresholdLimitReached => _monitor != null && _monitor.IsThresholdLimitReached;

        /// <summary>
        /// Raised whenever a new FPS snapshot is produced.
        /// </summary>
        public event System.Action<FpsSnapshot> SnapshotUpdated;

        /// <summary>
        /// Raised when FPS stays below the configured threshold long enough.
        /// </summary>
        public event System.Action ThresholdReached;

        /// <summary>
        /// Enables automatic updates from the Unity Update loop.
        /// </summary>
        public void StartMonitoring() => _isUpdating = true;

        /// <summary>
        /// Disables automatic updates from the Unity Update loop.
        /// </summary>
        public void StopMonitoring() => _isUpdating = false;

        /// <summary>
        /// Enables or disables threshold monitoring.
        /// </summary>
        public void SetThresholdMonitoring(bool enabled) => _monitor?.SetThresholdEnabled(enabled);

        /// <summary>
        /// Resets calculator and threshold state.
        /// </summary>
        public void ResetMonitor() => _monitor?.Reset();

        /// <summary>
        /// Forces a snapshot update and fires <see cref="SnapshotUpdated"/>.
        /// </summary>
        public void ForceUpdate()
        {
            if (_monitor == null)
            {
                return;
            }

            FpsSnapshot snapshot = _monitor.ForceUpdate();
            SnapshotUpdated?.Invoke(snapshot);
        }

        private void OnFocusChanged(bool focused)
        {
            _isFocused = focused;
        }

        #region UNITY CALLBACKS
        private void Awake()
        {
            _isFocused = Application.isFocused;
            _monitor = CreateMonitor();
            _monitor.SetThresholdEnabled(_threshold.EnabledByDefault);
            _monitor.ThresholdReached += HandleThresholdReached;
            _isUpdating = _autoUpdate;

            if (_dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (_monitor != null)
            {
                _monitor.ThresholdReached -= HandleThresholdReached;
                if (_monitor is System.IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }

        private void Update()
        {
            if (!_isUpdating || _monitor == null)
            {
                return;
            }

            if (_monitor.TryUpdate(Time.deltaTime, _isFocused, out FpsSnapshot snapshot))
            {
                SnapshotUpdated?.Invoke(snapshot);
            }
        }

        private void OnApplicationFocus(bool focusStatus)
        {
            OnFocusChanged(focusStatus);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            OnFocusChanged(!pauseStatus);
        }
        #endregion

        private IFpsMonitor CreateMonitor()
        {
            var calculatorSettings = new FpsCalculatorSettings(
                _calculator.UpdateInterval,
                _calculator.MedianLearnRate,
                _calculator.AverageSmoothing);

            var thresholdSettings = new FpsThresholdSettings(
                _threshold.ThresholdFps,
                _threshold.RequiredDuration);

            var calculator = new FpsCalculator(calculatorSettings);
            var thresholdMonitor = new FpsThresholdMonitor(thresholdSettings);

            return new FpsMonitor(calculator, thresholdMonitor);
        }

        private void HandleThresholdReached()
        {
            ThresholdReached?.Invoke();
        }

        /// <summary>
        /// Inspector-facing settings for FPS calculation.
        /// </summary>
        [System.Serializable]
        private sealed class CalculatorSettings
        {
            [Min(0.05f)] public float UpdateInterval = FpsCalculatorSettings.DefaultUpdateInterval;
            [Range(0f, 1f)] public float MedianLearnRate = FpsCalculatorSettings.DefaultMedianLearnRate;
            [Range(0f, 1f)] public float AverageSmoothing = FpsCalculatorSettings.DefaultAverageSmoothing;
        }

        /// <summary>
        /// Inspector-facing settings for the low-FPS threshold monitor.
        /// </summary>
        [System.Serializable]
        private sealed class ThresholdSettings
        {
            [Min(1f)] public float ThresholdFps = FpsThresholdSettings.DefaultThresholdFps;
            [Min(0.1f)] public float RequiredDuration = FpsThresholdSettings.DefaultRequiredDuration;
            public bool EnabledByDefault = false;
        }
    }
}
