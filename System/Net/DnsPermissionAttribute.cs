using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x020000E1 RID: 225
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class DnsPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060007BB RID: 1979 RVA: 0x0002B1B9 File Offset: 0x000293B9
		public DnsPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002B1C2 File Offset: 0x000293C2
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new DnsPermission(PermissionState.Unrestricted);
			}
			return new DnsPermission(PermissionState.None);
		}
	}
}
