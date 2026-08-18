using System;
using System.Net;

namespace MultiTarget.Demo
{
    /// <summary>Identifies the type of HTTP client to create.</summary>
    public enum HttpClientType
    {
        /// <summary>Standard synchronous client.</summary>
        Standard,
        /// <summary>Optimised client with connection pooling; uses <c>HttpClient</c>.</summary>
        Optimized,
    }

    /// <summary>
    /// Common contract for all HTTP service clients produced by
    /// <see cref="ServiceClientFactory"/>.
    /// </summary>
    public interface IServiceClient : IDisposable
    {
        string BaseUrl { get; }
        string Get(string relativePath);
    }

    /// <summary>
    /// Factory that creates <see cref="IServiceClient"/> instances.
    /// </summary>
    public static class ServiceClientFactory
    {
        public static IServiceClient CreateStandardClient(string baseUrl, CookieContainer? cookies = null)
            => Create(baseUrl, HttpClientType.Standard, cookies);

        public static IServiceClient CreateOptimizedClient(string baseUrl, CookieContainer? cookies = null)
            => Create(baseUrl, HttpClientType.Optimized, cookies);

        internal static IServiceClient Create(string baseUrl, HttpClientType type, CookieContainer? cookies = null)
        {
            switch (type)
            {
                case HttpClientType.Standard:
                    return new ModernHttpClientAdapter(baseUrl);

                case HttpClientType.Optimized:
                    return new ModernHttpClientAdapter(baseUrl, handlerLifetime: TimeSpan.FromMinutes(5));

                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        /// <summary>
        /// Attempts to retrieve a cached client for <paramref name="baseUrl"/>,
        /// returning <c>null</c> when caching is not supported on the current framework.
        /// </summary>
        public static IServiceClient? GetCachedClient(string baseUrl)
        {
            // Callers are responsible for managing client lifetimes via DI or a
            // shared HttpClient instance.
            return null;
        }
    }
}
