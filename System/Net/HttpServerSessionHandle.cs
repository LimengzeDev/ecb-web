using System;
using System.Security;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001EA RID: 490
	[SuppressUnmanagedCodeSecurity]
	internal sealed class HttpServerSessionHandle : CriticalHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012E0 RID: 4832 RVA: 0x00063D22 File Offset: 0x00061F22
		internal HttpServerSessionHandle(ulong id)
		{
			this.serverSessionId = id;
			base.SetHandle(new IntPtr(1));
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00063D3D File Offset: 0x00061F3D
		internal ulong DangerousGetServerSessionId()
		{
			return this.serverSessionId;
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00063D45 File Offset: 0x00061F45
		protected override bool ReleaseHandle()
		{
			return this.IsInvalid || Interlocked.Increment(ref this.disposed) != 1 || UnsafeNclNativeMethods.HttpApi.HttpCloseServerSession(this.serverSessionId) == 0U;
		}

		// Token: 0x0400151A RID: 5402
		private int disposed;

		// Token: 0x0400151B RID: 5403
		private ulong serverSessionId;
	}
}
