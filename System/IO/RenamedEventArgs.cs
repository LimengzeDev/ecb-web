using System;
using System.Security.Permissions;

namespace System.IO
{
	// Token: 0x02000403 RID: 1027
	public class RenamedEventArgs : FileSystemEventArgs
	{
		// Token: 0x06002693 RID: 9875 RVA: 0x000B19E9 File Offset: 0x000AFBE9
		public RenamedEventArgs(WatcherChangeTypes changeType, string directory, string name, string oldName) : base(changeType, directory, name)
		{
			if (!directory.EndsWith("\\", StringComparison.Ordinal))
			{
				directory += "\\";
			}
			this.oldName = oldName;
			this.oldFullPath = directory + oldName;
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x000B1A25 File Offset: 0x000AFC25
		public string OldFullPath
		{
			get
			{
				new FileIOPermission(FileIOPermissionAccess.Read, Path.GetPathRoot(this.oldFullPath)).Demand();
				return this.oldFullPath;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002695 RID: 9877 RVA: 0x000B1A43 File Offset: 0x000AFC43
		public string OldName
		{
			get
			{
				return this.oldName;
			}
		}

		// Token: 0x040020C8 RID: 8392
		private string oldName;

		// Token: 0x040020C9 RID: 8393
		private string oldFullPath;
	}
}
