using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004EA RID: 1258
	[Serializable]
	public class PerformanceCounterPermissionEntry
	{
		// Token: 0x06002F7F RID: 12159 RVA: 0x000D6684 File Offset: 0x000D4884
		public PerformanceCounterPermissionEntry(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
		{
			if (categoryName == null)
			{
				throw new ArgumentNullException("categoryName");
			}
			if ((permissionAccess & (PerformanceCounterPermissionAccess)(-8)) != PerformanceCounterPermissionAccess.None)
			{
				throw new ArgumentException(SR.GetString("InvalidParameter", new object[]
				{
					"permissionAccess",
					permissionAccess
				}));
			}
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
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
			this.categoryName = categoryName;
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000D671F File Offset: 0x000D491F
		internal PerformanceCounterPermissionEntry(ResourcePermissionBaseEntry baseEntry)
		{
			this.permissionAccess = (PerformanceCounterPermissionAccess)baseEntry.PermissionAccess;
			this.machineName = baseEntry.PermissionAccessPath[0];
			this.categoryName = baseEntry.PermissionAccessPath[1];
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x000D674F File Offset: 0x000D494F
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002F82 RID: 12162 RVA: 0x000D6757 File Offset: 0x000D4957
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x000D675F File Offset: 0x000D495F
		public PerformanceCounterPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000D6768 File Offset: 0x000D4968
		internal ResourcePermissionBaseEntry GetBaseEntry()
		{
			return new ResourcePermissionBaseEntry((int)this.PermissionAccess, new string[]
			{
				this.MachineName,
				this.CategoryName
			});
		}

		// Token: 0x040027EE RID: 10222
		private string categoryName;

		// Token: 0x040027EF RID: 10223
		private string machineName;

		// Token: 0x040027F0 RID: 10224
		private PerformanceCounterPermissionAccess permissionAccess;
	}
}
