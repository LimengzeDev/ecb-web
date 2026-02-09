using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001ED RID: 493
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeSspiAuthDataHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E7 RID: 4839 RVA: 0x00063D99 File Offset: 0x00061F99
		public SafeSspiAuthDataHandle() : base(true)
		{
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00063DA2 File Offset: 0x00061FA2
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SspiHelper.SspiFreeAuthIdentity(this.handle) == SecurityStatus.OK;
		}
	}
}
