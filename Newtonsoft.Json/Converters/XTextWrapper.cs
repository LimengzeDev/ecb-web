using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000063 RID: 99
	internal class XTextWrapper : XObjectWrapper
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000D611 File Offset: 0x0000B811
		private XText Text
		{
			get
			{
				return (XText)base.WrappedNode;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000D61E File Offset: 0x0000B81E
		public XTextWrapper(XText text) : base(text)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000D627 File Offset: 0x0000B827
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000D634 File Offset: 0x0000B834
		public override string Value
		{
			get
			{
				return this.Text.Value;
			}
			set
			{
				this.Text.Value = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000D642 File Offset: 0x0000B842
		public override IXmlNode ParentNode
		{
			get
			{
				if (this.Text.Parent == null)
				{
					return null;
				}
				return XContainerWrapper.WrapNode(this.Text.Parent);
			}
		}
	}
}
