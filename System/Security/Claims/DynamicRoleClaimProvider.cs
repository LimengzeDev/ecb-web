using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Security.Claims
{
	// Token: 0x02000438 RID: 1080
	public static class DynamicRoleClaimProvider
	{
		// Token: 0x0600286D RID: 10349 RVA: 0x000B9A6C File Offset: 0x000B7C6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use ClaimsAuthenticationManager to add claims to a ClaimsIdentity", true)]
		public static void AddDynamicRoleClaims(ClaimsIdentity claimsIdentity, IEnumerable<Claim> claims)
		{
			claimsIdentity.ExternalClaims.Add(claims);
		}
	}
}
