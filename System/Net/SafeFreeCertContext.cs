using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F8 RID: 504
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCertContext : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001315 RID: 4885 RVA: 0x000644D0 File Offset: 0x000626D0
		internal SafeFreeCertContext() : base(true)
		{
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x000644D9 File Offset: 0x000626D9
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Set(IntPtr value)
		{
			this.handle = value;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000644E2 File Offset: 0x000626E2
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandles.CertFreeCertificateContext(this.handle);
			return true;
		}

		// Token: 0x04001531 RID: 5425
		private const string CRYPT32 = "crypt32.dll";

		// Token: 0x04001532 RID: 5426
		private const string ADVAPI32 = "advapi32.dll";

		// Token: 0x04001533 RID: 5427
		private const uint CRYPT_ACQUIRE_SILENT_FLAG = 64U;
	}
}
