using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F0 RID: 752
	[SuppressUnmanagedCodeSecurity]
	internal class SafeFreeMibTable : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001A57 RID: 6743 RVA: 0x0007FB2C File Offset: 0x0007DD2C
		public SafeFreeMibTable() : base(true)
		{
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x0007FB35 File Offset: 0x0007DD35
		protected override bool ReleaseHandle()
		{
			UnsafeNetInfoNativeMethods.FreeMibTable(this.handle);
			this.handle = IntPtr.Zero;
			return true;
		}
	}
}
