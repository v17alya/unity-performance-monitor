using Gamenator.Performance.Fps;
using NUnit.Framework;

namespace Gamenator.Performance.Fps.Tests
{
    /// <summary>
    /// Unit tests for <see cref="FpsThresholdMonitor"/>.
    /// </summary>
    public class FpsThresholdMonitorTests
    {
        /// <summary>
        /// Triggers when FPS stays below the threshold long enough.
        /// </summary>
        [Test]
        public void Update_TriggersEvent_WhenThresholdBreachedLongEnough()
        {
            var settings = new FpsThresholdSettings(30f, 1f);
            var monitor = new FpsThresholdMonitor(settings)
            {
                Enabled = true
            };

            int triggered = 0;
            monitor.ThresholdReached += () => triggered++;

            for (int i = 0; i < 5; i++)
            {
                monitor.Update(0.2f, 10f);
            }

            Assert.AreEqual(1, triggered);
            Assert.IsTrue(monitor.IsLimitReached);
        }

        /// <summary>
        /// Clears the limit reached flag after a reset.
        /// </summary>
        [Test]
        public void Reset_ClearsLimitReached()
        {
            var settings = new FpsThresholdSettings(30f, 0.2f);
            var monitor = new FpsThresholdMonitor(settings)
            {
                Enabled = true
            };

            monitor.Update(0.2f, 10f);
            Assert.IsTrue(monitor.IsLimitReached);

            monitor.Reset();
            Assert.IsFalse(monitor.IsLimitReached);
        }
    }
}
