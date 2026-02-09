using System;
using System.Security;

namespace System.Net
{
	// Token: 0x020001FC RID: 508
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCredential_SECURITY : SafeFreeCredentials
	{
		// Token: 0x06001326 RID: 4902 RVA: 0x000648BD File Offset: 0x00062ABD
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles_SECURITY.FreeCredentialsHandle(ref this._handle) == 0;
		}
	}
}
