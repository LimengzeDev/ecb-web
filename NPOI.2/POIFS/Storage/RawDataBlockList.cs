using System;
using System.Collections;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000291 RID: 657
	public class RawDataBlockList : BlockListImpl
	{
		// Token: 0x060017C4 RID: 6084 RVA: 0x00042C68 File Offset: 0x00040E68
		public RawDataBlockList(Stream stream, int bigBlockSize)
		{
			IList list = new ArrayList();
			RawDataBlock rawDataBlock;
			do
			{
				rawDataBlock = new RawDataBlock(stream, bigBlockSize);
				if (rawDataBlock.HasData)
				{
					list.Add(rawDataBlock);
				}
			}
			while (!rawDataBlock.EOF);
			RawDataBlock[] array = new RawDataBlock[list.Count];
			list.CopyTo(array, 0);
			ListManagedBlock[] array2 = (ListManagedBlock[])array;
			this.SetBlocks(ref array2);
		}
	}
}
