using System;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001F8 RID: 504
	public abstract class BlockStore
	{
		// Token: 0x0600125A RID: 4698
		public abstract int GetBlockStoreBlockSize();

		// Token: 0x0600125B RID: 4699
		public abstract ByteBuffer GetBlockAt(int offset);

		// Token: 0x0600125C RID: 4700
		public abstract ByteBuffer CreateBlockIfNeeded(int offset);

		// Token: 0x0600125D RID: 4701
		public abstract BATBlockAndIndex GetBATBlockAndIndex(int offset);

		// Token: 0x0600125E RID: 4702
		public abstract int GetNextBlock(int offset);

		// Token: 0x0600125F RID: 4703
		public abstract void SetNextBlock(int offset, int nextBlock);

		// Token: 0x06001260 RID: 4704
		public abstract int GetFreeBlock();

		// Token: 0x06001261 RID: 4705
		public abstract ChainLoopDetector GetChainLoopDetector();
	}
}
