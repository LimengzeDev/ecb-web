using System;

namespace System.Security.Policy
{
	// Token: 0x02000507 RID: 1287
	[Flags]
	internal enum TrustManagerPromptOptions
	{
		// Token: 0x04003655 RID: 13909
		None = 0,
		// Token: 0x04003656 RID: 13910
		StopApp = 1,
		// Token: 0x04003657 RID: 13911
		RequiresPermissions = 2,
		// Token: 0x04003658 RID: 13912
		WillHaveFullTrust = 4,
		// Token: 0x04003659 RID: 13913
		AddsShortcut = 8,
		// Token: 0x0400365A RID: 13914
		LocalNetworkSource = 16,
		// Token: 0x0400365B RID: 13915
		LocalComputerSource = 32,
		// Token: 0x0400365C RID: 13916
		InternetSource = 64,
		// Token: 0x0400365D RID: 13917
		TrustedSitesSource = 128,
		// Token: 0x0400365E RID: 13918
		UntrustedSitesSource = 256
	}
}
