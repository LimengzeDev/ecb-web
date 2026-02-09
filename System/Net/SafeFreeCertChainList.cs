using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F6 RID: 502
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeFreeCertChainList : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600130C RID: 4876 RVA: 0x00064248 File Offset: 0x00062448
		internal SafeFreeCertChainList() : base(true)
		{
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00064254 File Offset: 0x00062454
		public override string ToString()
		{
			return "0x" + base.DangerousGetHandle().ToString("x");
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0006427E File Offset: 0x0006247E
		protected override bool ReleaseHandle()
		{
			UnsafeNclNativeMethods.SafeNetHandles.CertFreeCertificateChainList(this.handle);
			return true;
		}
	}
}
