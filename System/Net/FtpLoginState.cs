using System;

namespace System.Net
{
	// Token: 0x020001B0 RID: 432
	internal enum FtpLoginState : byte
	{
		// Token: 0x040013D9 RID: 5081
		NotLoggedIn,
		// Token: 0x040013DA RID: 5082
		LoggedIn,
		// Token: 0x040013DB RID: 5083
		LoggedInButNeedsRelogin,
		// Token: 0x040013DC RID: 5084
		ReloginFailed
	}
}
