using Gamenator.Performance.Fps;
using NUnit.Framework;

namespace Gamenator.Performance.Fps.Tests
{
    /// <summary>
    /// Unit tests for <see cref="FpsCalculator"/>.
    /// </summary>
    public class FpsCalculatorTests
    {
        /// <summary>
        /// Emits a snapshot when the update interval elapses.
        /// </summary>
        [Test]
        public void Update_ReturnsSnapshot_WhenIntervalElapsed()
        {
            var settings = new FpsCalculatorSettings(0.5f, 0.05f, 0.1f);
            var calculator = new FpsCalculator(settings);

            bool updated = calculator.Update(0.25f, out _);
            Assert.IsFalse(updated);

            updated = calculator.Update(0.25f, out FpsSnapshot snapshot);
            Assert.IsTrue(updated);
            Assert.AreEqual(4, snapshot.CurrentFps);
        }

        /// <summary>
        /// Keeps the empty snapshot when no frames were accumulated.
        /// </summary>
        [Test]
        public void ForceUpdate_WithoutFrames_ReturnsEmptySnapshot()
        {
            var settings = FpsCalculatorSettings.Default;
            var calculator = new FpsCalculator(settings);

            FpsSnapshot snapshot = calculator.ForceUpdate();

            Assert.AreEqual(0, snapshot.CurrentFps);
            Assert.AreEqual(0f, snapshot.MedianFps);
            Assert.AreEqual(0f, snapshot.AverageFps);
        }

        /// <summary>
        /// Clears cached snapshot data after a reset.
        /// </summary>
        [Test]
        public void Reset_ClearsSnapshot()
        {
            var settings = new FpsCalculatorSettings(0.2f, 0.05f, 0.1f);
            var calculator = new FpsCalculator(settings);

            calculator.Update(0.1f, out _);
            calculator.Update(0.1f, out _);
            calculator.ForceUpdate();

            calculator.Reset();

            Assert.AreEqual(0, calculator.Current.CurrentFps);
        }
    }
}
