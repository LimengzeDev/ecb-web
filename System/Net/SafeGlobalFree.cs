using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F2 RID: 498
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeGlobalFree : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012F8 RID: 4856 RVA: 0x00064004 File Offset: 0x00062204
		private SafeGlobalFree() : base(true)
		{
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0006400D File Offset: 0x0006220D
		private SafeGlobalFree(bool ownsHandle) : base(ownsHandle)
		{
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00064016 File Offset: 0x00062216
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.GlobalFree(this.handle) == IntPtr.Zero;
		}
	}
}
