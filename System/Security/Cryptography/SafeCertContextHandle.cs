using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x02000459 RID: 1113
	internal sealed class SafeCertContextHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002968 RID: 10600 RVA: 0x000BC1C5 File Offset: 0x000BA3C5
		private SafeCertContextHandle() : base(true)
		{
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000BC1CE File Offset: 0x000BA3CE
		internal SafeCertContextHandle(IntPtr handle) : base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x0600296A RID: 10602 RVA: 0x000BC1E0 File Offset: 0x000BA3E0
		internal static SafeCertContextHandle InvalidHandle
		{
			get
			{
				SafeCertContextHandle safeCertContextHandle = new SafeCertContextHandle(IntPtr.Zero);
				GC.SuppressFinalize(safeCertContextHandle);
				return safeCertContextHandle;
			}
		}

		// Token: 0x0600296B RID: 10603
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("crypt32.dll", SetLastError = true)]
		private static extern bool CertFreeCertificateContext(IntPtr pCertContext);

		// Token: 0x0600296C RID: 10604 RVA: 0x000BC1FF File Offset: 0x000BA3FF
		protected override bool ReleaseHandle()
		{
			return SafeCertContextHandle.CertFreeCertificateContext(this.handle);
		}
	}
}
