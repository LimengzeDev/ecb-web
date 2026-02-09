using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000031 RID: 49
	[SuppressUnmanagedCodeSecurity]
	public sealed class SafeProcessHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x00010857 File Offset: 0x0000EA57
		internal SafeProcessHandle() : base(true)
		{
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00010860 File Offset: 0x0000EA60
		internal SafeProcessHandle(IntPtr handle) : base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00010870 File Offset: 0x0000EA70
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		public SafeProcessHandle(IntPtr existingHandle, bool ownsHandle) : base(ownsHandle)
		{
			base.SetHandle(existingHandle);
		}

		// Token: 0x060002AA RID: 682
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern SafeProcessHandle OpenProcess(int access, bool inherit, int processId);

		// Token: 0x060002AB RID: 683 RVA: 0x00010880 File Offset: 0x0000EA80
		internal void InitialSetHandle(IntPtr h)
		{
			this.handle = h;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00010889 File Offset: 0x0000EA89
		protected override bool ReleaseHandle()
		{
			return SafeNativeMethods.CloseHandle(this.handle);
		}

		// Token: 0x04000395 RID: 917
		internal static SafeProcessHandle InvalidHandle = new SafeProcessHandle(IntPtr.Zero);
	}
}
