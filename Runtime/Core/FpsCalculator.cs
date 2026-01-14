namespace Gamenator.Performance.Fps
{
    /// <summary>
    /// Calculates FPS snapshots over a fixed update interval.
    /// </summary>
    public sealed class FpsCalculator : IFpsCalculator
    {
        private const float MinDeltaTime = 1e-6f;

        private readonly FpsCalculatorSettings _settings;
        private float _accum;
        private int _frames;
        private float _timeLeft;

        private float _median;
        private float _average;
        private FpsSnapshot _snapshot;

        /// <summary>
        /// Creates a calculator configured by <paramref name="settings"/>.
        /// </summary>
        public FpsCalculator(FpsCalculatorSettings settings)
        {
            _settings = settings;
            _timeLeft = _settings.UpdateInterval;
            _snapshot = FpsSnapshot.Empty;
        }

        /// <summary>
        /// Latest cached snapshot.
        /// </summary>
        public FpsSnapshot Current => _snapshot;

        /// <summary>
        /// Updates accumulator state; returns true when a new snapshot is produced.
        /// </summary>
        public bool Update(float deltaTime, out FpsSnapshot snapshot)
        {
            if (!IsValidDelta(deltaTime))
            {
                snapshot = _snapshot;
                return false;
            }

            _timeLeft -= deltaTime;
            _accum += 1f / deltaTime;
            _frames++;

            if (_timeLeft > 0f)
            {
                snapshot = _snapshot;
                return false;
            }

            snapshot = CalculateSnapshot();
            _snapshot = snapshot;
            ResetTimer();
            return true;
        }

        /// <summary>
        /// Forces snapshot calculation from accumulated data.
        /// </summary>
        public FpsSnapshot ForceUpdate()
        {
            if (_frames > 0 && _accum > 0f)
            {
                _snapshot = CalculateSnapshot();
            }

            ResetTimer();
            return _snapshot;
        }

        /// <summary>
        /// Clears accumulated state and resets the snapshot.
        /// </summary>
        public void Reset()
        {
            _median = 0f;
            _average = 0f;
            _snapshot = FpsSnapshot.Empty;
            ResetTimer();
        }

        private FpsSnapshot CalculateSnapshot()
        {
            float fps = _accum / _frames;
            float absFps = Abs(fps);

            _average += (absFps - _average) * _settings.AverageSmoothing;
            _median += Sign(fps - _median) * Min(_average * _settings.MedianLearnRate, Abs(fps - _median));

            int current = (int)fps;
            return new FpsSnapshot(current, _median, _average);
        }

        private void ResetTimer()
        {
            _timeLeft = _settings.UpdateInterval;
            _accum = 0f;
            _frames = 0;
        }

        private static bool IsValidDelta(float deltaTime)
        {
            return !(deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime));
        }

        private static float Abs(float value) => value < 0f ? -value : value;
        private static float Min(float a, float b) => a < b ? a : b;
        private static float Sign(float value) => value > 0f ? 1f : value < 0f ? -1f : 0f;
    }
}
