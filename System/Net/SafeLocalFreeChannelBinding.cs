using System;
using System.Security;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x02000202 RID: 514
	[SuppressUnmanagedCodeSecurity]
	internal class SafeLocalFreeChannelBinding : ChannelBinding
	{
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x00065BD0 File Offset: 0x00063DD0
		public override int Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00065BD8 File Offset: 0x00063DD8
		public static SafeLocalFreeChannelBinding LocalAlloc(int cb)
		{
			SafeLocalFreeChannelBinding safeLocalFreeChannelBinding = UnsafeNclNativeMethods.SafeNetHandles.LocalAllocChannelBinding(0, (UIntPtr)((ulong)((long)cb)));
			if (safeLocalFreeChannelBinding.IsInvalid)
			{
				safeLocalFreeChannelBinding.SetHandleAsInvalid();
				throw new OutOfMemoryException();
			}
			safeLocalFreeChannelBinding.size = cb;
			return safeLocalFreeChannelBinding;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00065C0F File Offset: 0x00063E0F
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.LocalFree(this.handle) == IntPtr.Zero;
		}

		// Token: 0x04001540 RID: 5440
		private const int LMEM_FIXED = 0;

		// Token: 0x04001541 RID: 5441
		private int size;
	}
}
