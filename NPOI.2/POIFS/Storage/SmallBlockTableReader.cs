using System;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x020002E9 RID: 745
	public class SmallBlockTableReader
	{
		// Token: 0x06001B31 RID: 6961 RVA: 0x0004CA18 File Offset: 0x0004AC18
		public static BlockList GetSmallDocumentBlocks(RawDataBlockList blockList, RootProperty root, int sbatStart)
		{
			BlockList blockList2 = new SmallDocumentBlockList(SmallDocumentBlock.Extract(blockList.FetchBlocks(root.StartBlock, -1)));
			new BlockAllocationTableReader(blockList.FetchBlocks(sbatStart, -1), blockList2);
			return blockList2;
		}
	}
}
