using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000070 RID: 112
	public interface IDynamicDataSource
	{
		// Token: 0x0600046B RID: 1131
		Stream GetSource(ZipEntry entry, string name);
	}
}
