using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002EF RID: 751
	[SuppressUnmanagedCodeSecurity]
	internal class SafeCancelMibChangeNotify : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001A55 RID: 6741 RVA: 0x0007FAF8 File Offset: 0x0007DCF8
		public SafeCancelMibChangeNotify() : base(true)
		{
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0007FB04 File Offset: 0x0007DD04
		protected override bool ReleaseHandle()
		{
			uint num = UnsafeNetInfoNativeMethods.CancelMibChangeNotify2(this.handle);
			this.handle = IntPtr.Zero;
			return num == 0U;
		}
	}
}
