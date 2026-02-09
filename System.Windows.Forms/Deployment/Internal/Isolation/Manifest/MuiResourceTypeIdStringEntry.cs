using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Deployment.Internal.Isolation.Manifest
{
	// Token: 0x02000082 RID: 130
	[StructLayout(LayoutKind.Sequential)]
	internal class MuiResourceTypeIdStringEntry : IDisposable
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00008680 File Offset: 0x00006880
		~MuiResourceTypeIdStringEntry()
		{
			this.Dispose(false);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000086B0 File Offset: 0x000068B0
		void IDisposable.Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000086BC File Offset: 0x000068BC
		[SecuritySafeCritical]
		public void Dispose(bool fDisposing)
		{
			if (this.StringIds != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(this.StringIds);
				this.StringIds = IntPtr.Zero;
			}
			if (this.IntegerIds != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(this.IntegerIds);
				this.IntegerIds = IntPtr.Zero;
			}
			if (fDisposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x04000232 RID: 562
		[MarshalAs(UnmanagedType.SysInt)]
		public IntPtr StringIds;

		// Token: 0x04000233 RID: 563
		public uint StringIdsSize;

		// Token: 0x04000234 RID: 564
		[MarshalAs(UnmanagedType.SysInt)]
		public IntPtr IntegerIds;

		// Token: 0x04000235 RID: 565
		public uint IntegerIdsSize;
	}
}
