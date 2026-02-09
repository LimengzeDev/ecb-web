using System;

namespace System.IO
{
	// Token: 0x020003FC RID: 1020
	public class FileSystemEventArgs : EventArgs
	{
		// Token: 0x0600264F RID: 9807 RVA: 0x000B071D File Offset: 0x000AE91D
		public FileSystemEventArgs(WatcherChangeTypes changeType, string directory, string name)
		{
			this.changeType = changeType;
			this.name = name;
			if (!directory.EndsWith("\\", StringComparison.Ordinal))
			{
				directory += "\\";
			}
			this.fullPath = directory + name;
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x000B075B File Offset: 0x000AE95B
		public WatcherChangeTypes ChangeType
		{
			get
			{
				return this.changeType;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x000B0763 File Offset: 0x000AE963
		public string FullPath
		{
			get
			{
				return this.fullPath;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000B076B File Offset: 0x000AE96B
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0400209A RID: 8346
		private WatcherChangeTypes changeType;

		// Token: 0x0400209B RID: 8347
		private string name;

		// Token: 0x0400209C RID: 8348
		private string fullPath;
	}
}
