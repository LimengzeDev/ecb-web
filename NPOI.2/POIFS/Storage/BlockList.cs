using System;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200028E RID: 654
	public interface BlockList
	{
		// Token: 0x060017B9 RID: 6073
		void Zap(int index);

		// Token: 0x060017BA RID: 6074
		ListManagedBlock Remove(int index);

		// Token: 0x060017BB RID: 6075
		ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock);

		// Token: 0x170006B0 RID: 1712
		// (set) Token: 0x060017BC RID: 6076
		BlockAllocationTableReader BAT { set; }
	}
}
