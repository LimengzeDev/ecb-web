using System;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001F9 RID: 505
	public class ChainLoopDetector
	{
		// Token: 0x06001263 RID: 4707 RVA: 0x00042CE4 File Offset: 0x00040EE4
		public ChainLoopDetector(long rawSize, BlockStore blockStore)
		{
			this.blockStore = blockStore;
			int num = (int)Math.Ceiling(1.0 * (double)(rawSize / (long)blockStore.GetBlockStoreBlockSize()));
			this.used_blocks = new bool[num];
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00042D25 File Offset: 0x00040F25
		public void Claim(int offset)
		{
			if (offset >= this.used_blocks.Length)
			{
				return;
			}
			if (this.used_blocks[offset])
			{
				throw new InvalidOperationException("Potential loop detected - Block " + offset + " was already claimed but was just requested again");
			}
			this.used_blocks[offset] = true;
		}

		// Token: 0x04000A96 RID: 2710
		private bool[] used_blocks;

		// Token: 0x04000A97 RID: 2711
		private BlockStore blockStore;
	}
}
