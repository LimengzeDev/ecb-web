using System;
using System.Runtime.InteropServices;

namespace System.Web
{
	// Token: 0x020000D4 RID: 212
	internal sealed class ProcessImpersonationContext : ImpersonationContext
	{
		// Token: 0x06000E01 RID: 3585 RVA: 0x00027B6C File Offset: 0x00025D6C
		internal ProcessImpersonationContext()
		{
			base.ImpersonateToken(new HandleRef(this, IntPtr.Zero));
		}
	}
}
