using System;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000207 RID: 519
	public interface BATManaged
	{
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001346 RID: 4934
		int CountBlocks { get; }

		// Token: 0x17000572 RID: 1394
		// (set) Token: 0x06001347 RID: 4935
		int StartBlock { set; }
	}
}
