using System;
using System.Net;

namespace MultiTarget.Demo
{
    // ── .NET Framework implementation ──────────────────────────────────────────
#if NETFRAMEWORK

    /// <summary>
    /// <see cref="IServiceClient"/> backed by <see cref="WebClient"/>.
    /// Available only on .NET Framework where <c>System.Net.WebClient</c> is part of
    /// the full framework and supports cookie containers and proxy configuration.
    /// </summary>
    internal sealed class LegacyWebClientAdapter : IServiceClient
    {
        private readonly WebClient _client;

        public string BaseUrl { get; }

        /// <summary>When <c>true</c>, sets the <c>Connection: keep-alive</c> header.</summary>
        public bool UseKeepAlive { get; set; }

        public LegacyWebClientAdapter(string baseUrl, CookieContainer? cookies = null)
        {
            BaseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));
            _client = new WebClient();

            if (cookies != null)
            {
                // WebClient does not natively expose CookieContainer, so we use a
                // custom derived class or headers approach on .NET Framework.
                _client.Headers[HttpRequestHeader.Cookie] =
                    cookies.GetCookieHeader(new Uri(BaseUrl));
            }
        }

        public string Get(string relativePath)
        {
            if (UseKeepAlive)
                _client.Headers[HttpRequestHeader.Connection] = "keep-alive";

            return _client.DownloadString($"{BaseUrl}/{relativePath.TrimStart('/')}");
        }

        public void Dispose() => _client.Dispose();
    }

    /// <summary>
    /// Simple in-memory cache for reusing <see cref="LegacyWebClientAdapter"/> instances
    /// keyed by base URL.  Only available on .NET Framework.
    /// </summary>
    internal static class ServiceClientCache
    {
        private static readonly System.Collections.Generic.Dictionary<string, IServiceClient> _store
            = new System.Collections.Generic.Dictionary<string, IServiceClient>(StringComparer.OrdinalIgnoreCase);

        private static readonly object _lock = new object();

        public static IServiceClient Get(string baseUrl)
        {
            lock (_lock)
            {
                if (!_store.TryGetValue(baseUrl, out var client))
                {
                    client = new LegacyWebClientAdapter(baseUrl);
                    _store[baseUrl] = client;
                }
                return client;
            }
        }
    }

#else

    // ── .NET Standard implementation ────────────────────────────────────────────

    /// <summary>
    /// <see cref="IServiceClient"/> backed by <see cref="System.Net.Http.HttpClient"/>.
    /// Used on .NET Standard and later runtimes where <c>HttpClient</c> is the
    /// recommended HTTP abstraction.
    /// </summary>
    internal sealed class ModernHttpClientAdapter : IServiceClient
    {
        private readonly System.Net.Http.HttpClient _http;

        public string BaseUrl { get; }

        public ModernHttpClientAdapter(string baseUrl, TimeSpan? handlerLifetime = null)
        {
            BaseUrl = baseUrl?.TrimEnd('/') ?? throw new ArgumentNullException(nameof(baseUrl));

            var handler = new System.Net.Http.HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer(),
            };

            _http = new System.Net.Http.HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl + "/"),
            };
        }

        public string Get(string relativePath)
        {
            using (var response = _http.GetAsync(relativePath.TrimStart('/')).GetAwaiter().GetResult())
            {
                response.EnsureSuccessStatusCode();
                return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
        }

        public void Dispose() => _http.Dispose();
    }

#endif
}
