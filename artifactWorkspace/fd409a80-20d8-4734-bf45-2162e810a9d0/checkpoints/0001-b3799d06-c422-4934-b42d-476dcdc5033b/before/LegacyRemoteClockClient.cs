using System;
using System.Net;

namespace MultiTarget.Demo
{
    /// <summary>
    /// Thin wrapper around <see cref="System.Net.WebClient"/> that issues a simple
    /// HTTP GET to a time-sync endpoint.
    /// </summary>
    /// <remarks>
    /// This type is compiled only for .NET Framework because it relies on
    /// <see cref="System.Net.WebProxy"/> and the <c>System.Web</c> assembly,
    /// neither of which are available on .NET Standard.
    /// </remarks>
#if NETFRAMEWORK
    internal sealed class LegacyRemoteClockClient
    {
        private readonly string _baseUrl;

        // IWebProxy is available everywhere, but WebProxy (the concrete class) is
        // .NET Framework only in the System.Web ecosystem used here.
        private readonly IWebProxy _proxy;

        public LegacyRemoteClockClient(string baseUrl, IWebProxy? proxy = null)
        {
            _baseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));
            _proxy = proxy ?? WebRequest.DefaultWebProxy;
        }

        /// <summary>
        /// Issues a synchronous GET request to <c>/api/time</c> and parses the
        /// returned ISO-8601 string into a <see cref="DateTime"/>.
        /// </summary>
        public DateTime FetchUtcNow()
        {
            using (var client = new WebClient())
            {
                client.Proxy = _proxy;
                string raw = client.DownloadString($"{_baseUrl}/api/time");
                return DateTime.Parse(raw, null, System.Globalization.DateTimeStyles.RoundtripKind);
            }
        }
    }
#endif
}
