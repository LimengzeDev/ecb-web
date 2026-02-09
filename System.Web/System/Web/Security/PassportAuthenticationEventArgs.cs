using System;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Web.Security
{
	// Token: 0x020005E9 RID: 1513
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportAuthenticationEventArgs : EventArgs
	{
		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06004C5E RID: 19550 RVA: 0x00104D41 File Offset: 0x00102F41
		// (set) Token: 0x06004C5F RID: 19551 RVA: 0x00104D49 File Offset: 0x00102F49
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

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x06004C60 RID: 19552 RVA: 0x00104D52 File Offset: 0x00102F52
		public HttpContext Context
		{
			get
			{
				return this._Context;
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x00104D5A File Offset: 0x00102F5A
		public PassportIdentity Identity
		{
			get
			{
				return this._Identity;
			}
		}

		// Token: 0x06004C62 RID: 19554 RVA: 0x00104D62 File Offset: 0x00102F62
		public PassportAuthenticationEventArgs(PassportIdentity identity, HttpContext context)
		{
			this._Identity = identity;
			this._Context = context;
		}

		// Token: 0x04002902 RID: 10498
		private IPrincipal _User;

		// Token: 0x04002903 RID: 10499
		private HttpContext _Context;

		// Token: 0x04002904 RID: 10500
		private PassportIdentity _Identity;
	}
}
