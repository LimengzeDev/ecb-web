using System;
using System.Security.Permissions;
using System.Security.Policy;

namespace System.Web.Hosting
{
	// Token: 0x020007A4 RID: 1956
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class HostSecurityPolicyResolver
	{
		// Token: 0x06005CC6 RID: 23750 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual HostSecurityPolicyResults ResolvePolicy(Evidence evidence)
		{
			return HostSecurityPolicyResults.DefaultPolicy;
		}
	}
}
