using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004D0 RID: 1232
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Event, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public class EventLogPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06002E6C RID: 11884 RVA: 0x000D1496 File Offset: 0x000CF696
		public EventLogPermissionAttribute(SecurityAction action) : base(action)
		{
			this.machineName = ".";
			this.permissionAccess = EventLogPermissionAccess.Write;
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x000D14B2 File Offset: 0x000CF6B2
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x000D14BA File Offset: 0x000CF6BA
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (!SyntaxCheck.CheckMachineName(value))
				{
					throw new ArgumentException(SR.GetString("InvalidProperty", new object[]
					{
						"MachineName",
						value
					}));
				}
				this.machineName = value;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x000D14ED File Offset: 0x000CF6ED
		// (set) Token: 0x06002E70 RID: 11888 RVA: 0x000D14F5 File Offset: 0x000CF6F5
		public EventLogPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
			set
			{
				this.permissionAccess = value;
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000D14FE File Offset: 0x000CF6FE
		public override IPermission CreatePermission()
		{
			if (base.Unrestricted)
			{
				return new EventLogPermission(PermissionState.Unrestricted);
			}
			return new EventLogPermission(this.PermissionAccess, this.MachineName);
		}

		// Token: 0x0400275B RID: 10075
		private string machineName;

		// Token: 0x0400275C RID: 10076
		private EventLogPermissionAccess permissionAccess;
	}
}
