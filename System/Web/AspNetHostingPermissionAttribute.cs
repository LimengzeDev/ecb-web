using System;
using System.Security;
using System.Security.Permissions;

namespace System.Web
{
	// Token: 0x02000069 RID: 105
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class AspNetHostingPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0001EA5B File Offset: 0x0001CC5B
		public AspNetHostingPermissionAttribute(SecurityAction action) : base(action)
		{
			this._level = AspNetHostingPermissionLevel.None;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0001EA74 File Offset: 0x0001CC74
		public AspNetHostingPermissionLevel Level
		{
			get
			{
				return this._level;
			}
			set
			{
				AspNetHostingPermission.VerifyAspNetHostingPermissionLevel(value, "Level");
				this._level = value;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001EA88 File Offset: 0x0001CC88
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new AspNetHostingPermission(PermissionState.Unrestricted);
			}
			return new AspNetHostingPermission(this._level);
		}

		// Token: 0x04000BC8 RID: 3016
		private AspNetHostingPermissionLevel _level;
	}
}
