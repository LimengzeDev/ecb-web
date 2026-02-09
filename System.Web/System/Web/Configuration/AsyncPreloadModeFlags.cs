using System;

namespace System.Web.Configuration
{
	// Token: 0x0200069B RID: 1691
	[Flags]
	public enum AsyncPreloadModeFlags
	{
		// Token: 0x04002AFC RID: 11004
		None = 0,
		// Token: 0x04002AFD RID: 11005
		Form = 1,
		// Token: 0x04002AFE RID: 11006
		FormMultiPart = 2,
		// Token: 0x04002AFF RID: 11007
		NonForm = 4,
		// Token: 0x04002B00 RID: 11008
		AllFormTypes = 3,
		// Token: 0x04002B01 RID: 11009
		All = 7
	}
}
