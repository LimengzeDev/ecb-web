using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace System.Web.Security
{
	// Token: 0x020005EF RID: 1519
	internal class RoleClaimProvider
	{
		// Token: 0x06004CB9 RID: 19641 RVA: 0x00106370 File Offset: 0x00104570
		public RoleClaimProvider(RolePrincipal rolePrincipal, ClaimsIdentity subject)
		{
			this._rolePrincipal = rolePrincipal;
			this._subject = subject;
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06004CBA RID: 19642 RVA: 0x00106388 File Offset: 0x00104588
		public IEnumerable<Claim> Claims
		{
			get
			{
				foreach (string value in this._rolePrincipal.GetRoles())
				{
					yield return new Claim(this._subject.RoleClaimType, value, "http://www.w3.org/2001/XMLSchema#string", this._rolePrincipal.ProviderName, this._rolePrincipal.ProviderName, this._subject);
				}
				string[] array = null;
				yield break;
			}
		}

		// Token: 0x0400290E RID: 10510
		private RolePrincipal _rolePrincipal;

		// Token: 0x0400290F RID: 10511
		private ClaimsIdentity _subject;
	}
}
