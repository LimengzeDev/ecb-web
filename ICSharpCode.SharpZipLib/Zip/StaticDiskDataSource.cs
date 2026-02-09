using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000071 RID: 113
	public class StaticDiskDataSource : IStaticDataSource
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x0001847C File Offset: 0x0001747C
		public StaticDiskDataSource(string fileName)
		{
			this.fileName_ = fileName;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00018498 File Offset: 0x00017498
		public Stream GetSource()
		{
			return File.Open(this.fileName_, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x040002F2 RID: 754
		private string fileName_;
	}
}
