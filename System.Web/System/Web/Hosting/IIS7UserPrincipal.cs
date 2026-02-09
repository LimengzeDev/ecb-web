using System;
using System.Security.Principal;

namespace System.Web.Hosting
{
	// Token: 0x020007AF RID: 1967
	internal sealed class IIS7UserPrincipal : IPrincipal
	{
		// Token: 0x06005DB6 RID: 23990 RVA: 0x00144B3E File Offset: 0x00142D3E
		internal IIS7UserPrincipal(IIS7WorkerRequest wr, IIdentity identity)
		{
			this._wr = wr;
			this._identity = identity;
		}

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x00144B54 File Offset: 0x00142D54
		public IIdentity Identity
		{
			get
			{
				return this._identity;
			}
		}

		// Token: 0x06005DB8 RID: 23992 RVA: 0x00144B5C File Offset: 0x00142D5C
		public bool IsInRole(string role)
		{
			return this._wr.IsUserInRole(role);
		}

		// Token: 0x04003130 RID: 12592
		private IIdentity _identity;

		// Token: 0x04003131 RID: 12593
		private IIS7WorkerRequest _wr;
	}
}
