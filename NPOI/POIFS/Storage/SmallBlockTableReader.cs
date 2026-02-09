using System;
using NPOI.POIFS.Common;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000331 RID: 817
	public class SmallBlockTableReader
	{
		// Token: 0x06001ED8 RID: 7896 RVA: 0x0006AF7C File Offset: 0x0006917C
		public static BlockList GetSmallDocumentBlocks(POIFSBigBlockSize bigBlockSize, RawDataBlockList blockList, RootProperty root, int sbatStart)
		{
			BlockList blockList2 = new SmallDocumentBlockList(SmallDocumentBlock.Extract(bigBlockSize, blockList.FetchBlocks(root.StartBlock, -1)));
			new BlockAllocationTableReader(bigBlockSize, blockList.FetchBlocks(sbatStart, -1), blockList2);
			return blockList2;
		}
	}
}
