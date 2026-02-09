using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EC RID: 492
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeInternetHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E5 RID: 4837 RVA: 0x00063D83 File Offset: 0x00061F83
		public SafeInternetHandle() : base(true)
		{
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00063D8C File Offset: 0x00061F8C
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.WinHttp.WinHttpCloseHandle(this.handle);
		}
	}
}
