using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions
{
	// Token: 0x0200000D RID: 13
	[SuppressUnmanagedCodeSecurity]
	internal static class NativeMethods
	{
		// Token: 0x0600003E RID: 62
		[SuppressUnmanagedCodeSecurity]
		[DllImport("Ole32")]
		internal static extern void CoGetContextToken(out IntPtr contextToken);

		// Token: 0x0600003F RID: 63
		[SuppressUnmanagedCodeSecurity]
		[DllImport("Ole32")]
		internal static extern void CoGetDefaultContext(int aptType, ref Guid contextInterface, out SafeIUnknown safeUnknown);
	}
}
