using System;
using System.Security;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000033 RID: 51
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeThreadHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060002B1 RID: 689 RVA: 0x000108BD File Offset: 0x0000EABD
		internal SafeThreadHandle() : base(true)
		{
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000108C6 File Offset: 0x0000EAC6
		internal void InitialSetHandle(IntPtr h)
		{
			base.SetHandle(h);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000108CF File Offset: 0x0000EACF
		protected override bool ReleaseHandle()
		{
			return SafeNativeMethods.CloseHandle(this.handle);
		}
	}
}
