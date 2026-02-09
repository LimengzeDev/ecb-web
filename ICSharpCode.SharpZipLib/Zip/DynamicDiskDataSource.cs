using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000072 RID: 114
	public class DynamicDiskDataSource : IDynamicDataSource
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x000184C8 File Offset: 0x000174C8
		public Stream GetSource(ZipEntry entry, string name)
		{
			Stream result = null;
			if (name != null)
			{
				result = File.Open(name, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
			return result;
		}
	}
}
