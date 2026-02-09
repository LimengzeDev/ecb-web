using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000502 RID: 1282
	[Flags]
	public enum TreeNodeTypes
	{
		// Token: 0x04002476 RID: 9334
		None = 0,
		// Token: 0x04002477 RID: 9335
		Root = 1,
		// Token: 0x04002478 RID: 9336
		Parent = 2,
		// Token: 0x04002479 RID: 9337
		Leaf = 4,
		// Token: 0x0400247A RID: 9338
		All = 7
	}
}
