using System;
using System.Collections;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.Util
{
	// Token: 0x0200002D RID: 45
	public interface ZipEntrySource
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001F6 RID: 502
		IEnumerator Entries { get; }

		// Token: 0x060001F7 RID: 503
		Stream GetInputStream(ZipEntry entry);

		// Token: 0x060001F8 RID: 504
		void Close();
	}
}
