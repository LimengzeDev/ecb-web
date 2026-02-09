using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004CE RID: 1230
	[Serializable]
	public sealed class EventLogPermission : ResourcePermissionBase
	{
		// Token: 0x06002E63 RID: 11875 RVA: 0x000D13B1 File Offset: 0x000CF5B1
		public EventLogPermission()
		{
			this.SetNames();
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000D13BF File Offset: 0x000CF5BF
		public EventLogPermission(PermissionState state) : base(state)
		{
			this.SetNames();
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x000D13CE File Offset: 0x000CF5CE
		public EventLogPermission(EventLogPermissionAccess permissionAccess, string machineName)
		{
			this.SetNames();
			this.AddPermissionAccess(new EventLogPermissionEntry(permissionAccess, machineName));
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000D13EC File Offset: 0x000CF5EC
		public EventLogPermission(EventLogPermissionEntry[] permissionAccessEntries)
		{
			if (permissionAccessEntries == null)
			{
				throw new ArgumentNullException("permissionAccessEntries");
			}
			this.SetNames();
			for (int i = 0; i < permissionAccessEntries.Length; i++)
			{
				this.AddPermissionAccess(permissionAccessEntries[i]);
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000D142A File Offset: 0x000CF62A
		public EventLogPermissionEntryCollection PermissionEntries
		{
			get
			{
				if (this.innerCollection == null)
				{
					this.innerCollection = new EventLogPermissionEntryCollection(this, base.GetPermissionEntries());
				}
				return this.innerCollection;
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000D144C File Offset: 0x000CF64C
		internal void AddPermissionAccess(EventLogPermissionEntry entry)
		{
			base.AddPermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000D145A File Offset: 0x000CF65A
		internal new void Clear()
		{
			base.Clear();
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000D1462 File Offset: 0x000CF662
		internal void RemovePermissionAccess(EventLogPermissionEntry entry)
		{
			base.RemovePermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000D1470 File Offset: 0x000CF670
		private void SetNames()
		{
			base.PermissionAccessType = typeof(EventLogPermissionAccess);
			base.TagNames = new string[]
			{
				"Machine"
			};
		}

		// Token: 0x04002753 RID: 10067
		private EventLogPermissionEntryCollection innerCollection;
	}
}
