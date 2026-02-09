using System;
using System.Security.Principal;

namespace System.Web.Security
{
	// Token: 0x020005EE RID: 1518
	[Obsolete("This type is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
	public sealed class PassportPrincipal : GenericPrincipal
	{
		// Token: 0x06004CB8 RID: 19640 RVA: 0x00106366 File Offset: 0x00104566
		public PassportPrincipal(PassportIdentity identity, string[] roles) : base(identity, roles)
		{
		}
	}
}
