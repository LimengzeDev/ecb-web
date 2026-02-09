using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000066 RID: 102
	internal class XAttributeWrapper : XObjectWrapper
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000D6F3 File Offset: 0x0000B8F3
		private XAttribute Attribute
		{
			get
			{
				return (XAttribute)base.WrappedNode;
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000D700 File Offset: 0x0000B900
		public XAttributeWrapper(XAttribute attribute) : base(attribute)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000D709 File Offset: 0x0000B909
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000D716 File Offset: 0x0000B916
		public override string Value
		{
			get
			{
				return this.Attribute.Value;
			}
			set
			{
				this.Attribute.Value = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000D724 File Offset: 0x0000B924
		public override string LocalName
		{
			get
			{
				return this.Attribute.Name.LocalName;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000D736 File Offset: 0x0000B936
		public override string NamespaceUri
		{
			get
			{
				return this.Attribute.Name.NamespaceName;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000D748 File Offset: 0x0000B948
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Attribute.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Attribute.Parent);
			}
		}
	}
}
