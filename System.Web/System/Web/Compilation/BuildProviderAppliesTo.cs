using System;

namespace System.Web.Compilation
{
	// Token: 0x0200080B RID: 2059
	[Flags]
	public enum BuildProviderAppliesTo
	{
		// Token: 0x0400333F RID: 13119
		Web = 1,
		// Token: 0x04003340 RID: 13120
		Code = 2,
		// Token: 0x04003341 RID: 13121
		Resources = 4,
		// Token: 0x04003342 RID: 13122
		All = 7
	}
}
