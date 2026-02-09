using System;
using System.Collections;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000290 RID: 656
	public class SmallDocumentBlockList : BlockListImpl
	{
		// Token: 0x060017C3 RID: 6083 RVA: 0x00042C30 File Offset: 0x00040E30
		public SmallDocumentBlockList(IList blocks)
		{
			SmallDocumentBlock[] array = new SmallDocumentBlock[blocks.Count];
			blocks.CopyTo(array, 0);
			ListManagedBlock[] array2 = (ListManagedBlock[])array;
			this.SetBlocks(ref array2);
		}
	}
}
