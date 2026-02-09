using System;
using System.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200005C RID: 92
	internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x06000399 RID: 921 RVA: 0x0000D225 File Offset: 0x0000B425
		public XmlElementWrapper(XmlElement element) : base(element)
		{
			this._element = element;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000D238 File Offset: 0x0000B438
		public void SetAttributeNode(IXmlNode attribute)
		{
			XmlNodeWrapper xmlNodeWrapper = (XmlNodeWrapper)attribute;
			this._element.SetAttributeNode((XmlAttribute)xmlNodeWrapper.WrappedNode);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000D263 File Offset: 0x0000B463
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this._element.GetPrefixOfNamespace(namespaceUri);
		}

		// Token: 0x04000141 RID: 321
		private readonly XmlElement _element;
	}
}
