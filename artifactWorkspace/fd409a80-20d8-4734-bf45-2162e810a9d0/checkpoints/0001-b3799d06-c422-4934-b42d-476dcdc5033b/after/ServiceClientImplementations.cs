using System;
using System.Net;

namespace MultiTarget.Demo
{
    /// <summary>
    /// <see cref="IServiceClient"/> backed by <see cref="System.Net.Http.HttpClient"/>.
    /// Uses <c>HttpClient</c> which is the recommended HTTP abstraction on modern .NET.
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
}
