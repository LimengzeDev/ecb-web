using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200057A RID: 1402
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class License : IDisposable
	{
		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060033E6 RID: 13286
		public abstract string LicenseKey { get; }

		// Token: 0x060033E7 RID: 13287
		public abstract void Dispose();
	}
}
