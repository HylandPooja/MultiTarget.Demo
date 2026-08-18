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
    /// <para>
    /// Pattern: <c>#if NETFRAMEWORK</c> guards a private field and constructor body
    /// that depend on a .NET Framework-only type (<see cref="LegacyRemoteClockClient"/>).
    /// On .NET Standard the constructor throws <see cref="NotImplementedException"/> until
    /// a cross-platform implementation is provided.
    /// </para>
    /// </summary>
    public class SynchronizedTimeProvider : ITimeProvider
    {
        private static readonly TimeSpan MaxTimeSinceLastSync = TimeSpan.FromHours(1);

        private static DateTime _lastSyncUtc = DateTime.MinValue;
        private static TimeSpan _offset = TimeSpan.Zero;
        private static readonly object _lock = new object();

#if NETFRAMEWORK  // (NETCONV_REMOTE_CLOCK_NETFRAMEWORK)
        // LegacyRemoteClockClient uses HttpWebRequest, which requires the full .NET
        // Framework System.Net stack that is not available on .NET Standard.
        private readonly LegacyRemoteClockClient _remoteClockClient;
#endif

        /// <param name="serverBaseUrl">Base URL of the time-sync endpoint.</param>
        public SynchronizedTimeProvider(string serverBaseUrl)
        {
#if NETFRAMEWORK  // (NETCONV_REMOTE_CLOCK_NETFRAMEWORK)
            _remoteClockClient = new LegacyRemoteClockClient(serverBaseUrl);
#else
            throw new NotImplementedException(
                "SynchronizedTimeProvider is not yet implemented for .NET Standard / .NET Core.");
#endif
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
#if NETFRAMEWORK  // (NETCONV_REMOTE_CLOCK_NETFRAMEWORK)
            return _remoteClockClient.FetchUtcNow();
#else
            throw new NotImplementedException();
#endif
        }
    }
}
