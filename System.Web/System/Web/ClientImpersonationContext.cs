using System;
using System.Runtime.InteropServices;
using System.Web.Hosting;

namespace System.Web
{
	// Token: 0x020000D6 RID: 214
	internal sealed class ClientImpersonationContext : ImpersonationContext
	{
		// Token: 0x06000E03 RID: 3587 RVA: 0x00027B9E File Offset: 0x00025D9E
		internal ClientImpersonationContext(HttpContext context)
		{
			this.Start(context, true);
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00027BAE File Offset: 0x00025DAE
		internal ClientImpersonationContext(HttpContext context, bool throwOnError)
		{
			this.Start(context, throwOnError);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00027BC0 File Offset: 0x00025DC0
		private void Start(HttpContext context, bool throwOnError)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				if (context != null)
				{
					intPtr = context.ImpersonationToken;
				}
				else
				{
					intPtr = HostingEnvironment.ApplicationIdentityToken;
				}
			}
			catch
			{
				if (throwOnError)
				{
					throw;
				}
			}
			if (intPtr != IntPtr.Zero)
			{
				base.ImpersonateToken(new HandleRef(this, intPtr));
			}
		}
	}
}
