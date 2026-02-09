using System;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020000F7 RID: 247
	public interface Entry
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060008C4 RID: 2244
		string Name { get; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060008C5 RID: 2245
		bool IsDirectoryEntry { get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060008C6 RID: 2246
		bool IsDocumentEntry { get; }

		// Token: 0x060008C7 RID: 2247
		bool Delete();

		// Token: 0x060008C8 RID: 2248
		bool RenameTo(string newName);
	}
}
