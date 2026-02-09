using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	// Token: 0x020005F9 RID: 1529
	public sealed class WindowsAuthenticationEventArgs : EventArgs
	{
		// Token: 0x170016BC RID: 5820
		// (get) Token: 0x06004D5F RID: 19807 RVA: 0x0010CCFF File Offset: 0x0010AEFF
		// (set) Token: 0x06004D60 RID: 19808 RVA: 0x0010CD07 File Offset: 0x0010AF07
		public IPrincipal User
		{
			get
			{
				return this._User;
			}
			[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
			set
			{
				this._User = value;
			}
		}

		// Token: 0x170016BD RID: 5821
		// (get) Token: 0x06004D61 RID: 19809 RVA: 0x0010CD10 File Offset: 0x0010AF10
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x170016BE RID: 5822
		// (get) Token: 0x06004D62 RID: 19810 RVA: 0x0010CD18 File Offset: 0x0010AF18
		public WindowsIdentity Identity
		{
			get
			{
				return this._Identity;
			}
		}

		// Token: 0x06004D63 RID: 19811 RVA: 0x0010CD20 File Offset: 0x0010AF20
		public WindowsAuthenticationEventArgs(WindowsIdentity identity, HttpContext context)
		{
			this._Identity = identity;
			this._Context = context;
		}

		// Token: 0x0400294C RID: 10572
		private IPrincipal _User;

		// Token: 0x0400294D RID: 10573
		private HttpContext _Context;

		// Token: 0x0400294E RID: 10574
		private WindowsIdentity _Identity;
	}
}
