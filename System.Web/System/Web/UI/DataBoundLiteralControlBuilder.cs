using System;

namespace System.Web.UI
{
	// Token: 0x02000271 RID: 625
	internal class DataBoundLiteralControlBuilder : ControlBuilder
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x00057204 File Offset: 0x00055404
		internal DataBoundLiteralControlBuilder()
		{
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x00060874 File Offset: 0x0005EA74
		internal void AddLiteralString(string s)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder != null && lastBuilder is string)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(s);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x000608A4 File Offset: 0x0005EAA4
		internal void AddDataBindingExpression(CodeBlockBuilder codeBlockBuilder)
		{
			object lastBuilder = base.GetLastBuilder();
			if (lastBuilder == null || lastBuilder is CodeBlockBuilder)
			{
				base.AddSubBuilder(null);
			}
			base.AddSubBuilder(codeBlockBuilder);
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x000608D1 File Offset: 0x0005EAD1
		internal int GetStaticLiteralsCount()
		{
			return (base.SubBuilders.Count + 1) / 2;
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x000608E2 File Offset: 0x0005EAE2
		internal int GetDataBoundLiteralCount()
		{
			return base.SubBuilders.Count / 2;
		}
	}
}
