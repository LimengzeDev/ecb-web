using System;
using System.Net.NetworkInformation;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EB RID: 491
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeCloseIcmpHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E3 RID: 4835 RVA: 0x00063D6D File Offset: 0x00061F6D
		private SafeCloseIcmpHandle() : base(true)
		{
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00063D76 File Offset: 0x00061F76
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNetInfoNativeMethods.IcmpCloseHandle(this.handle);
		}
	}
}
