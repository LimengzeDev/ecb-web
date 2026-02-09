using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E8 RID: 488
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeCloseHandle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012D9 RID: 4825 RVA: 0x00063CA6 File Offset: 0x00061EA6
		private SafeCloseHandle()
		{
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00063CAE File Offset: 0x00061EAE
		internal IntPtr DangerousGetHandle()
		{
			return this.handle;
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00063CB6 File Offset: 0x00061EB6
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this._disposed) != 1 || UnsafeNclNativeMethods.SafeNetHandles.CloseHandle(this.handle);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00063CDB File Offset: 0x00061EDB
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void Abort()
		{
			this.ReleaseHandle();
			base.SetHandleAsInvalid();
		}

		// Token: 0x04001518 RID: 5400
		private int _disposed;
	}
}
