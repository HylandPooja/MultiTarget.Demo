using System.Globalization;
using System.IO;
using System.Xml;

namespace MultiTarget.Demo
{
    /// <summary>
    /// An <see cref="XmlReader"/> wrapper that supports optional case-insensitive
    /// element / attribute name matching.
    /// </summary>
    /// <remarks>
    /// Pattern: the class is <c>public</c> on .NET Framework (where external callers may
    /// reference it directly) but <c>internal</c> on .NET Standard, because there it is
    /// consumed only inside this assembly.
    /// </remarks>
#if NETFRAMEWORK  // Keep public on .NET Framework for backward-compatibility with existing consumers.
    public
#else
    internal
#endif
    sealed class XmlReaderWrapper : XmlReader
    {
        private readonly bool _caseInsensitive;
        private readonly XmlTextReader _inner;
        private bool _disposed;

        public XmlReaderWrapper(TextReader textReader, bool caseInsensitive = false)
        {
            _caseInsensitive = caseInsensitive;

            // ProhibitDtd guards against XXE attacks.
#pragma warning disable CA3075
            _inner = new XmlTextReader(textReader);
#pragma warning restore CA3075
            _inner.XmlResolver = null;
#pragma warning disable CS0618  // ProhibitDtd is obsolete in newer SDKs but correctly sets DtdProcessing.Prohibit
            _inner.ProhibitDtd = true;
#pragma warning restore CS0618
        }

        // ── Name comparison helpers ──────────────────────────────────────────────

        public override bool IsStartElement(string name)
            => MoveToContent() == XmlNodeType.Element
               && string.Compare(Name, name, _caseInsensitive, CultureInfo.InvariantCulture) == 0;

        public override bool IsStartElement(string localname, string ns)
        {
            if (MoveToContent() != XmlNodeType.Element)
                return false;

            return string.Compare(LocalName, localname, _caseInsensitive, CultureInfo.InvariantCulture) == 0
                && string.Compare(NamespaceURI, ns, _caseInsensitive, CultureInfo.InvariantCulture) == 0;
        }

        // ── XmlReader abstract members ──────────────────────────────────────────

        public override int AttributeCount => _inner.AttributeCount;
        public override string BaseURI => _inner.BaseURI;
        public override int Depth => _inner.Depth;
        public override bool EOF => _inner.EOF;
        public override bool HasValue => _inner.HasValue;
        public override bool IsEmptyElement => _inner.IsEmptyElement;
        public override string LocalName => _inner.LocalName;
        public override XmlNameTable NameTable => _inner.NameTable;
        public override string NamespaceURI => _inner.NamespaceURI;
        public override XmlNodeType NodeType => _inner.NodeType;
        public override string Prefix => _inner.Prefix;
        public override ReadState ReadState => _inner.ReadState;
        public override string Value => _inner.Value;

        public override string GetAttribute(int i) => _inner.GetAttribute(i);
        public override string GetAttribute(string name) => _inner.GetAttribute(name);
        public override string GetAttribute(string name, string namespaceURI) => _inner.GetAttribute(name, namespaceURI);
        public override string LookupNamespace(string prefix) => _inner.LookupNamespace(prefix);
        public override bool MoveToAttribute(string name) => _inner.MoveToAttribute(name);
        public override bool MoveToAttribute(string name, string ns) => _inner.MoveToAttribute(name, ns);
        public override bool MoveToElement() => _inner.MoveToElement();
        public override bool MoveToFirstAttribute() => _inner.MoveToFirstAttribute();
        public override bool MoveToNextAttribute() => _inner.MoveToNextAttribute();
        public override bool Read() => _inner.Read();
        public override bool ReadAttributeValue() => _inner.ReadAttributeValue();
        public override void ResolveEntity() => _inner.ResolveEntity();
        public override void Close() => _inner.Close();

        // ── IDisposable ─────────────────────────────────────────────────────────

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                    _inner.Close();

                _disposed = true;
            }
            base.Dispose(disposing);
        }
    }
}
