using System;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001E9 RID: 489
	[SuppressUnmanagedCodeSecurity]
	internal sealed class HttpRequestQueueV2Handle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012DD RID: 4829 RVA: 0x00063CEA File Offset: 0x00061EEA
		private HttpRequestQueueV2Handle()
		{
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00063CF2 File Offset: 0x00061EF2
		internal IntPtr DangerousGetHandle()
		{
			return this.handle;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00063CFA File Offset: 0x00061EFA
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this.disposed) != 1 || UnsafeNclNativeMethods.SafeNetHandles.HttpCloseRequestQueue(this.handle) == 0U;
		}

		// Token: 0x04001519 RID: 5401
		private int disposed;
	}
}
