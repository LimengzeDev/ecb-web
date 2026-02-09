using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Transactions
{
	// Token: 0x02000081 RID: 129
	internal sealed class SafeIUnknown : SafeHandle
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00014C18 File Offset: 0x00014018
		internal SafeIUnknown() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00014C34 File Offset: 0x00014034
		internal SafeIUnknown(IntPtr unknown) : base(IntPtr.Zero, true)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this.handle = unknown;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00014C78 File Offset: 0x00014078
		public override bool IsInvalid
		{
			get
			{
				return base.IsClosed || IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00014CA0 File Offset: 0x000140A0
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				Marshal.Release(handle);
			}
			return true;
		}
	}
}
