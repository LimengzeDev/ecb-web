using System;
using System.Collections.Generic;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000334 RID: 820
	public class SmallDocumentBlockList : BlockListImpl
	{
		// Token: 0x06001EF0 RID: 7920 RVA: 0x0006B463 File Offset: 0x00069663
		public SmallDocumentBlockList(List<SmallDocumentBlock> blocks)
		{
			this.SetBlocks((ListManagedBlock[])blocks.ToArray());
		}
	}
}
