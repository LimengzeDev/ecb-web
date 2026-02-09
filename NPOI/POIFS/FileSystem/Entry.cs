using System;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000080 RID: 128
	public interface Entry
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600031C RID: 796
		string Name { get; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600031D RID: 797
		bool IsDirectoryEntry { get; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600031E RID: 798
		bool IsDocumentEntry { get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600031F RID: 799
		DirectoryEntry Parent { get; }

		// Token: 0x06000320 RID: 800
		bool Delete();

		// Token: 0x06000321 RID: 801
		bool RenameTo(string newName);
	}
}
