using System;
using System.Runtime.InteropServices;

namespace System.Web
{
	// Token: 0x020000E4 RID: 228
	internal sealed class PerfInstanceDataHandle : SafeHandle
	{
		// Token: 0x06000E41 RID: 3649 RVA: 0x000288CC File Offset: 0x00026ACC
		internal PerfInstanceDataHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000288DA File Offset: 0x00026ADA
		internal IntPtr UnsafeHandle
		{
			get
			{
				return this.handle;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000288E2 File Offset: 0x00026AE2
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000288F4 File Offset: 0x00026AF4
		protected override bool ReleaseHandle()
		{
			UnsafeNativeMethods.PerfCloseAppCounters(this.handle);
			this.handle = IntPtr.Zero;
			return true;
		}
	}
}
