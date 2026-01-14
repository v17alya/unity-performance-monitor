using Gamenator.Performance.Fps;
using NUnit.Framework;

namespace Gamenator.Performance.Fps.Tests
{
    /// <summary>
    /// Unit tests for <see cref="FpsMonitor"/>.
    /// </summary>
    public class FpsMonitorTests
    {
        /// <summary>
        /// Threshold updates are ignored until at least one snapshot exists.
        /// </summary>
        [Test]
        public void TryUpdate_DoesNotTriggerThreshold_BeforeFirstSnapshot()
        {
            var calculatorSettings = new FpsCalculatorSettings(0.2f, 0.05f, 0.1f);
            var thresholdSettings = new FpsThresholdSettings(60f, 0.1f);
            var calculator = new FpsCalculator(calculatorSettings);
            var threshold = new FpsThresholdMonitor(thresholdSettings);
            var monitor = new FpsMonitor(calculator, threshold);

            monitor.SetThresholdEnabled(true);

            int triggered = 0;
            monitor.ThresholdReached += () => triggered++;

            monitor.TryUpdate(0.1f, true, out _);

            Assert.AreEqual(0, triggered);
        }

        /// <summary>
        /// Threshold updates trigger after a snapshot is produced.
        /// </summary>
        [Test]
        public void TryUpdate_TriggersThreshold_AfterSnapshot()
        {
            var calculatorSettings = new FpsCalculatorSettings(0.1f, 0.05f, 0.1f);
            var thresholdSettings = new FpsThresholdSettings(100f, 0.1f);
            var calculator = new FpsCalculator(calculatorSettings);
            var threshold = new FpsThresholdMonitor(thresholdSettings);
            var monitor = new FpsMonitor(calculator, threshold);

            monitor.SetThresholdEnabled(true);

            int triggered = 0;
            monitor.ThresholdReached += () => triggered++;

            monitor.TryUpdate(0.1f, true, out _);

            Assert.AreEqual(1, triggered);
        }
    }
}
