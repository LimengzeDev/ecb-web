using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000067 RID: 103
	internal class XElementWrapper : XContainerWrapper, IXmlElement, IXmlNode
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000D769 File Offset: 0x0000B969
		private XElement Element
		{
			get
			{
				return (XElement)base.WrappedNode;
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000D776 File Offset: 0x0000B976
		public XElementWrapper(XElement element) : base(element)
		{
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000D780 File Offset: 0x0000B980
		public void SetAttributeNode(IXmlNode attribute)
		{
			XObjectWrapper xobjectWrapper = (XObjectWrapper)attribute;
			this.Element.Add(xobjectWrapper.WrappedNode);
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000D7AD File Offset: 0x0000B9AD
		public override IList<IXmlNode> Attributes
		{
			get
			{
				return (from a in this.Element.Attributes()
				select new XAttributeWrapper(a)).Cast<IXmlNode>().ToList<IXmlNode>();
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000D7E6 File Offset: 0x0000B9E6
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000D7F3 File Offset: 0x0000B9F3
		public override string Value
		{
			get
			{
				return this.Element.Value;
			}
			set
			{
				this.Element.Value = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000D801 File Offset: 0x0000BA01
		public override string LocalName
		{
			get
			{
				return this.Element.Name.LocalName;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000D813 File Offset: 0x0000BA13
		public override string NamespaceUri
		{
			get
			{
				return this.Element.Name.NamespaceName;
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000D825 File Offset: 0x0000BA25
		public string GetPrefixOfNamespace(string namespaceUri)
		{
			return this.Element.GetPrefixOfNamespace(namespaceUri);
		}
	}
}
