using System;
using System.Runtime.InteropServices;
using System.Web.Hosting;

namespace System.Web
{
	// Token: 0x020000D5 RID: 213
	internal sealed class ApplicationImpersonationContext : ImpersonationContext
	{
		// Token: 0x06000E02 RID: 3586 RVA: 0x00027B85 File Offset: 0x00025D85
		internal ApplicationImpersonationContext()
		{
			base.ImpersonateToken(new HandleRef(this, HostingEnvironment.ApplicationIdentityToken));
		}
	}
}
