using System;
using System.IO;
using System.Net;

namespace MultiTarget.Demo.Streaming
{
    /// <summary>
    /// A <see cref="Stream"/> that transparently downloads content from a remote HTTP
    /// endpoint, buffering chunks on demand.
    /// </summary>
    public sealed class DownloadStream : Stream
    {
        public const int DefaultTimeoutMs = 5 * 60 * 1000; // 5 minutes

        private readonly Uri _downloadUri;
        private readonly CookieContainer? _cookies;

        private Stream? _innerStream;
        private WebResponse? _activeResponse;
        private long _position;
        private bool _disposed;
        private int _timeoutMs = DefaultTimeoutMs;

        /// <summary>
        /// Creates a <see cref="DownloadStream"/> using the system default proxy.
        /// </summary>
        public DownloadStream(Uri downloadUri, CookieContainer? cookies = null)
        {
            _downloadUri = downloadUri ?? throw new ArgumentNullException(nameof(downloadUri));
            _cookies = cookies;
        }

        // ── Public properties ──────────────────────────────────────────────────

        /// <summary>
        /// Gets or sets the request timeout in milliseconds.
        /// </summary>
        public int TimeoutMs
        {
            get => _timeoutMs;
            set => _timeoutMs = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
        }

        // ── Streaming helpers ──────────────────────────────────────────────────

        private void EnsureStreamOpen()
        {
            if (_innerStream != null)
                return;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(_downloadUri);
            request.Timeout = _timeoutMs;

            if (_cookies != null)
                request.CookieContainer = _cookies;

            _activeResponse = request.GetResponse();
            _innerStream = _activeResponse.GetResponseStream();
        }

        // ── Stream abstract members ────────────────────────────────────────────

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => _activeResponse?.ContentLength ?? -1;

        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException("DownloadStream does not support seeking.");
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            EnsureStreamOpen();
            int bytesRead = _innerStream!.Read(buffer, offset, count);
            _position += bytesRead;
            return bytesRead;
        }

        public override void Flush() { /* read-only stream */ }

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException("DownloadStream does not support seeking.");

        public override void SetLength(long value)
            => throw new NotSupportedException("DownloadStream is read-only.");

        public override void Write(byte[] buffer, int offset, int count)
            => throw new NotSupportedException("DownloadStream is read-only.");

        // ── IDisposable ────────────────────────────────────────────────────────

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _innerStream?.Dispose();
                    _activeResponse?.Dispose();
                }
                _disposed = true;
            }
            base.Dispose(disposing);
        }
    }
}
