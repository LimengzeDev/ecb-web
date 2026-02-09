using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004E7 RID: 1255
	[Serializable]
	public sealed class PerformanceCounterPermission : ResourcePermissionBase
	{
		// Token: 0x06002F6E RID: 12142 RVA: 0x000D64DF File Offset: 0x000D46DF
		public PerformanceCounterPermission()
		{
			this.SetNames();
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000D64ED File Offset: 0x000D46ED
		public PerformanceCounterPermission(PermissionState state) : base(state)
		{
			this.SetNames();
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000D64FC File Offset: 0x000D46FC
		public PerformanceCounterPermission(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
		{
			this.SetNames();
			this.AddPermissionAccess(new PerformanceCounterPermissionEntry(permissionAccess, machineName, categoryName));
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000D6518 File Offset: 0x000D4718
		public PerformanceCounterPermission(PerformanceCounterPermissionEntry[] permissionAccessEntries)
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

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x000D6556 File Offset: 0x000D4756
		public PerformanceCounterPermissionEntryCollection PermissionEntries
		{
			get
			{
				if (this.innerCollection == null)
				{
					this.innerCollection = new PerformanceCounterPermissionEntryCollection(this, base.GetPermissionEntries());
				}
				return this.innerCollection;
			}
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000D6578 File Offset: 0x000D4778
		internal void AddPermissionAccess(PerformanceCounterPermissionEntry entry)
		{
			base.AddPermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x000D6586 File Offset: 0x000D4786
		internal new void Clear()
		{
			base.Clear();
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000D658E File Offset: 0x000D478E
		internal void RemovePermissionAccess(PerformanceCounterPermissionEntry entry)
		{
			base.RemovePermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000D659C File Offset: 0x000D479C
		private void SetNames()
		{
			base.PermissionAccessType = typeof(PerformanceCounterPermissionAccess);
			base.TagNames = new string[]
			{
				"Machine",
				"Category"
			};
		}

		// Token: 0x040027E3 RID: 10211
		private PerformanceCounterPermissionEntryCollection innerCollection;
	}
}
