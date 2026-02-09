using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000330 RID: 816
	public class RawDataBlockList : BlockListImpl
	{
		// Token: 0x06001ED7 RID: 7895 RVA: 0x0006AF2C File Offset: 0x0006912C
		public RawDataBlockList(Stream stream, POIFSBigBlockSize bigBlockSize)
		{
			List<RawDataBlock> list = new List<RawDataBlock>();
			RawDataBlock rawDataBlock;
			do
			{
				rawDataBlock = new RawDataBlock(stream, bigBlockSize.GetBigBlockSize());
				if (rawDataBlock.HasData)
				{
					list.Add(rawDataBlock);
				}
			}
			while (!rawDataBlock.EOF);
			this.SetBlocks((ListManagedBlock[])list.ToArray());
		}
	}
}
