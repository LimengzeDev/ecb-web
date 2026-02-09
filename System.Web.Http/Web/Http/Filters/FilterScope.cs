using System;

namespace System.Web.Http.Filters
{
	// Token: 0x02000065 RID: 101
	public enum FilterScope
	{
		// Token: 0x040000A0 RID: 160
		Global,
		// Token: 0x040000A1 RID: 161
		Controller = 10,
		// Token: 0x040000A2 RID: 162
		Action = 20
	}
}
