using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001FF RID: 511
	internal class SafeNativeOverlapped : SafeHandle
	{
		// Token: 0x06001333 RID: 4915 RVA: 0x00065854 File Offset: 0x00063A54
		internal SafeNativeOverlapped() : this(IntPtr.Zero)
		{
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00065861 File Offset: 0x00063A61
		internal unsafe SafeNativeOverlapped(NativeOverlapped* handle) : this((IntPtr)((void*)handle))
		{
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0006586F File Offset: 0x00063A6F
		internal SafeNativeOverlapped(IntPtr handle) : base(IntPtr.Zero, true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00065884 File Offset: 0x00063A84
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x00065898 File Offset: 0x00063A98
		public unsafe void ReinitializeNativeOverlapped()
		{
			IntPtr handle = this.handle;
			if (handle != IntPtr.Zero)
			{
				((NativeOverlapped*)((void*)handle))->InternalHigh = IntPtr.Zero;
				((NativeOverlapped*)((void*)handle))->InternalLow = IntPtr.Zero;
				((NativeOverlapped*)((void*)handle))->EventHandle = IntPtr.Zero;
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000658EC File Offset: 0x00063AEC
		protected unsafe override bool ReleaseHandle()
		{
			IntPtr intPtr = Interlocked.Exchange(ref this.handle, IntPtr.Zero);
			if (intPtr != IntPtr.Zero && !NclUtilities.HasShutdownStarted)
			{
				Overlapped.Free((NativeOverlapped*)((void*)intPtr));
			}
			return true;
		}

		// Token: 0x0400153C RID: 5436
		internal static readonly SafeNativeOverlapped Zero = new SafeNativeOverlapped();
	}
}
