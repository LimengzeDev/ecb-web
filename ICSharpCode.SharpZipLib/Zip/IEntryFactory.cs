using System;
using ICSharpCode.SharpZipLib.Core;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200004B RID: 75
	public interface IEntryFactory
	{
		// Token: 0x06000301 RID: 769
		ZipEntry MakeFileEntry(string fileName);

		// Token: 0x06000302 RID: 770
		ZipEntry MakeFileEntry(string fileName, bool useFileSystem);

		// Token: 0x06000303 RID: 771
		ZipEntry MakeDirectoryEntry(string directoryName);

		// Token: 0x06000304 RID: 772
		ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem);

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000305 RID: 773
		// (set) Token: 0x06000306 RID: 774
		INameTransform NameTransform { get; set; }
	}
}
