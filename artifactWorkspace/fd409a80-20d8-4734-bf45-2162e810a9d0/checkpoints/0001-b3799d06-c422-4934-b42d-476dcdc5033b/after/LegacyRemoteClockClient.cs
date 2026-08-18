using System;
using System.Net;
using System.Net.Http;

namespace MultiTarget.Demo
{
    /// <summary>
    /// Thin wrapper around <see cref="HttpClient"/> that issues a simple
    /// HTTP GET to a time-sync endpoint.
    /// </summary>
    internal sealed class LegacyRemoteClockClient
    {
        private readonly string _baseUrl;
        private readonly HttpClient _httpClient;

        public LegacyRemoteClockClient(string baseUrl, IWebProxy? proxy = null)
        {
            _baseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));

            var handler = new HttpClientHandler();
            if (proxy != null)
            {
                handler.Proxy = proxy;
                handler.UseProxy = true;
            }

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(_baseUrl + "/")
            };
        }

        /// <summary>
        /// Issues a synchronous GET request to <c>/api/time</c> and parses the
        /// returned ISO-8601 string into a <see cref="DateTime"/>.
        /// </summary>
        public DateTime FetchUtcNow()
        {
            string raw = _httpClient.GetStringAsync("api/time").GetAwaiter().GetResult();
            return DateTime.Parse(raw, null, System.Globalization.DateTimeStyles.RoundtripKind);
        }
    }
}
