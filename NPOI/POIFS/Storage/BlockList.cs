using System;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000326 RID: 806
	public interface BlockList
	{
		// Token: 0x06001E8A RID: 7818
		void Zap(int index);

		// Token: 0x06001E8B RID: 7819
		ListManagedBlock Remove(int index);

		// Token: 0x06001E8C RID: 7820
		ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock);

		// Token: 0x170008EE RID: 2286
		// (set) Token: 0x06001E8D RID: 7821
		BlockAllocationTableReader BAT { set; }

		// Token: 0x06001E8E RID: 7822
		int BlockCount();
	}
}
