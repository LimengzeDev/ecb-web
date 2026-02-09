using System;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200000E RID: 14
	public class DirectoryEventArgs : ScanEventArgs
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00006FCC File Offset: 0x00005FCC
		public DirectoryEventArgs(string name, bool hasMatchingFiles) : base(name)
		{
			this.hasMatchingFiles_ = hasMatchingFiles;
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00006FE8 File Offset: 0x00005FE8
		public bool HasMatchingFiles
		{
			get
			{
				return this.hasMatchingFiles_;
			}
		}

		// Token: 0x04000073 RID: 115
		private bool hasMatchingFiles_;
	}
}
