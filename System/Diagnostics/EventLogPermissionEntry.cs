using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004D1 RID: 1233
	[Serializable]
	public class EventLogPermissionEntry
	{
		// Token: 0x06002E72 RID: 11890 RVA: 0x000D1520 File Offset: 0x000CF720
		public EventLogPermissionEntry(EventLogPermissionAccess permissionAccess, string machineName)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(SR.GetString("InvalidParameter", new object[]
				{
					"MachineName",
					machineName
				}));
			}
			this.permissionAccess = permissionAccess;
			this.machineName = machineName;
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x000D1560 File Offset: 0x000CF760
		internal EventLogPermissionEntry(ResourcePermissionBaseEntry baseEntry)
		{
			this.permissionAccess = (EventLogPermissionAccess)baseEntry.PermissionAccess;
			this.machineName = baseEntry.PermissionAccessPath[0];
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x000D1582 File Offset: 0x000CF782
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000D158A File Offset: 0x000CF78A
		public EventLogPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000D1594 File Offset: 0x000CF794
		internal ResourcePermissionBaseEntry GetBaseEntry()
		{
			return new ResourcePermissionBaseEntry((int)this.PermissionAccess, new string[]
			{
				this.MachineName
			});
		}

		// Token: 0x0400275D RID: 10077
		private string machineName;

		// Token: 0x0400275E RID: 10078
		private EventLogPermissionAccess permissionAccess;
	}
}
