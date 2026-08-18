using System.Globalization;
using System.IO;
using System.Xml;

namespace MultiTarget.Demo
{
    /// <summary>
    /// An <see cref="XmlReader"/> wrapper that supports optional case-insensitive
    /// element / attribute name matching.
    /// </summary>
    public sealed class XmlReaderWrapper : XmlReader
    {
        private readonly bool _caseInsensitive;
        private readonly XmlTextReader _inner;
        private bool _disposed;

        public XmlReaderWrapper(TextReader textReader, bool caseInsensitive = false)
        {
            _caseInsensitive = caseInsensitive;

#pragma warning disable CA3075
            _inner = new XmlTextReader(textReader);
#pragma warning restore CA3075
            _inner.XmlResolver = null;
            _inner.DtdProcessing = DtdProcessing.Prohibit;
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
