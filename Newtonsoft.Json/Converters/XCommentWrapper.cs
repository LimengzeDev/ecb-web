using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000064 RID: 100
	internal class XCommentWrapper : XObjectWrapper
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000D663 File Offset: 0x0000B863
		private XComment Text
		{
			get
			{
				return (XComment)base.WrappedNode;
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000D670 File Offset: 0x0000B870
		public XCommentWrapper(XComment text) : base(text)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x0000D679 File Offset: 0x0000B879
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0000D686 File Offset: 0x0000B886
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000D694 File Offset: 0x0000B894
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
