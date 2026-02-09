using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F1 RID: 497
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeLocalFree : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x00063F9C File Offset: 0x0006219C
		private SafeLocalFree() : base(true)
		{
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00063FA5 File Offset: 0x000621A5
		private SafeLocalFree(bool ownsHandle) : base(ownsHandle)
		{
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00063FB0 File Offset: 0x000621B0
		public static SafeLocalFree LocalAlloc(int cb)
		{
			SafeLocalFree safeLocalFree = UnsafeNclNativeMethods.SafeNetHandles.LocalAlloc(0, (UIntPtr)((ulong)((long)cb)));
			if (safeLocalFree.IsInvalid)
			{
				safeLocalFree.SetHandleAsInvalid();
				throw new OutOfMemoryException();
			}
			return safeLocalFree;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00063FE0 File Offset: 0x000621E0
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(this.handle) == IntPtr.Zero;
		}

		// Token: 0x04001520 RID: 5408
		private const int LMEM_FIXED = 0;

		// Token: 0x04001521 RID: 5409
		private const int NULL = 0;

		// Token: 0x04001522 RID: 5410
		public static SafeLocalFree Zero = new SafeLocalFree(false);
	}
}
