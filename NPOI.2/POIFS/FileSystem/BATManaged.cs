using System;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000014 RID: 20
	public interface BATManaged
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C5 RID: 197
		int CountBlocks { get; }

		// Token: 0x17000056 RID: 86
		// (set) Token: 0x060000C6 RID: 198
		int StartBlock { set; }
	}
}
