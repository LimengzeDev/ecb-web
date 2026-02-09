using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005A RID: 90
	internal class XmlDocumentWrapper : XmlNodeWrapper, IXmlDocument, IXmlNode
	{
		// Token: 0x0600038A RID: 906 RVA: 0x0000D0F5 File Offset: 0x0000B2F5
		public XmlDocumentWrapper(XmlDocument document) : base(document)
		{
			this._document = document;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000D105 File Offset: 0x0000B305
		public IXmlNode CreateComment(string data)
		{
			return new XmlNodeWrapper(this._document.CreateComment(data));
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000D118 File Offset: 0x0000B318
		public IXmlNode CreateTextNode(string text)
		{
			return new XmlNodeWrapper(this._document.CreateTextNode(text));
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000D12B File Offset: 0x0000B32B
		public IXmlNode CreateCDataSection(string data)
		{
			return new XmlNodeWrapper(this._document.CreateCDataSection(data));
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000D13E File Offset: 0x0000B33E
		public IXmlNode CreateWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateWhitespace(text));
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000D151 File Offset: 0x0000B351
		public IXmlNode CreateSignificantWhitespace(string text)
		{
			return new XmlNodeWrapper(this._document.CreateSignificantWhitespace(text));
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000D164 File Offset: 0x0000B364
		public IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			return new XmlNodeWrapper(this._document.CreateXmlDeclaration(version, encoding, standalone));
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000D179 File Offset: 0x0000B379
		public IXmlNode CreateProcessingInstruction(string target, string data)
		{
			return new XmlNodeWrapper(this._document.CreateProcessingInstruction(target, data));
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000D18D File Offset: 0x0000B38D
		public IXmlElement CreateElement(string elementName)
		{
			return new XmlElementWrapper(this._document.CreateElement(elementName));
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		public IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			return new XmlElementWrapper(this._document.CreateElement(qualifiedName, namespaceUri));
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000D1B4 File Offset: 0x0000B3B4
		public IXmlNode CreateAttribute(string name, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(name))
			{
				Value = value
			};
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			return new XmlNodeWrapper(this._document.CreateAttribute(qualifiedName, namespaceUri))
			{
				Value = value
			};
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000D204 File Offset: 0x0000B404
		public IXmlElement DocumentElement
		{
			get
			{
				if (this._document.DocumentElement == null)
				{
					return null;
				}
				return new XmlElementWrapper(this._document.DocumentElement);
			}
		}

		// Token: 0x04000140 RID: 320
		private readonly XmlDocument _document;
	}
}
