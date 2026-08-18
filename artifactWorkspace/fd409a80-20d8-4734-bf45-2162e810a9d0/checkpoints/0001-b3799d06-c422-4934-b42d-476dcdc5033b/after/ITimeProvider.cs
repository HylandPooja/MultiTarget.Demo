using System;

namespace MultiTarget.Demo
{
    /// <summary>
    /// Abstraction for obtaining the current time, allowing different implementations
    /// per target framework or test environment.
    /// </summary>
    public interface ITimeProvider
    {
        /// <summary>Returns the current UTC time.</summary>
        DateTime UtcNow { get; }
    }

    /// <summary>
    /// Default implementation that delegates directly to <see cref="DateTime.UtcNow"/>.
    /// </summary>
    public class DefaultTimeProvider : ITimeProvider
    {
        /// <inheritdoc/>
        public DateTime UtcNow => DateTime.UtcNow;
    }

    /// <summary>
    /// Time provider that periodically synchronises against a remote server clock.
    /// </summary>
    public class SynchronizedTimeProvider : ITimeProvider
    {
        private static readonly TimeSpan MaxTimeSinceLastSync = TimeSpan.FromHours(1);

        private static DateTime _lastSyncUtc = DateTime.MinValue;
        private static TimeSpan _offset = TimeSpan.Zero;
        private static readonly object _lock = new object();

        private readonly LegacyRemoteClockClient _remoteClockClient;

        /// <param name="serverBaseUrl">Base URL of the time-sync endpoint.</param>
        public SynchronizedTimeProvider(string serverBaseUrl)
        {
            _remoteClockClient = new LegacyRemoteClockClient(serverBaseUrl);
        }

        /// <inheritdoc/>
        public DateTime UtcNow
        {
            get
            {
                lock (_lock)
                {
                    if (DateTime.UtcNow - _lastSyncUtc > MaxTimeSinceLastSync)
                        SynchronizeTime();

                    return DateTime.UtcNow + _offset;
                }
            }
        }

        /// <summary>
        /// Fetches the server clock and recomputes the client–server time offset.
        /// </summary>
        public void SynchronizeTime()
        {
            DateTime start = DateTime.UtcNow;
            DateTime serverUtc = GetServerUtcNow();
            DateTime finish = DateTime.UtcNow;

            TimeSpan halfRtt = TimeSpan.FromTicks((finish - start).Ticks / 2);

            lock (_lock)
            {
                _offset = serverUtc + halfRtt - finish;
                _lastSyncUtc = start;
            }
        }

        /// <summary>
        /// Retrieves the current UTC time from the remote server.
        /// </summary>
        public DateTime GetServerUtcNow()
        {
            return _remoteClockClient.FetchUtcNow();
        }
    }
}
