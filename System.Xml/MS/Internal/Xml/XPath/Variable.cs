using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200003E RID: 62
	internal class Variable : AstNode
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x00007AE0 File Offset: 0x00005CE0
		public Variable(string name, string prefix)
		{
			this.localname = name;
			this.prefix = prefix;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00007AF6 File Offset: 0x00005CF6
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Variable;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00007AF9 File Offset: 0x00005CF9
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.Any;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00007AFC File Offset: 0x00005CFC
		public string Localname
		{
			get
			{
				return this.localname;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00007B04 File Offset: 0x00005D04
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		// Token: 0x040000D1 RID: 209
		private string localname;

		// Token: 0x040000D2 RID: 210
		private string prefix;
	}
}
