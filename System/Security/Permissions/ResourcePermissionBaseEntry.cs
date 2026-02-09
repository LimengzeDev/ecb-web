using System;

namespace System.Security.Permissions
{
	// Token: 0x02000489 RID: 1161
	[Serializable]
	public class ResourcePermissionBaseEntry
	{
		// Token: 0x06002B1B RID: 11035 RVA: 0x000C439D File Offset: 0x000C259D
		public ResourcePermissionBaseEntry()
		{
			this.permissionAccess = 0;
			this.accessPath = new string[0];
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x000C43B8 File Offset: 0x000C25B8
		public ResourcePermissionBaseEntry(int permissionAccess, string[] permissionAccessPath)
		{
			if (permissionAccessPath == null)
			{
				throw new ArgumentNullException("permissionAccessPath");
			}
			this.permissionAccess = permissionAccess;
			this.accessPath = permissionAccessPath;
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x000C43DC File Offset: 0x000C25DC
		public int PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x000C43E4 File Offset: 0x000C25E4
		public string[] PermissionAccessPath
		{
			get
			{
				return this.accessPath;
			}
		}

		// Token: 0x04002654 RID: 9812
		private string[] accessPath;

		// Token: 0x04002655 RID: 9813
		private int permissionAccess;
	}
}
