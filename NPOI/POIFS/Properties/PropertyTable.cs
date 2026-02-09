using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.Storage;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200031F RID: 799
	public class PropertyTable : PropertyTableBase, BlockWritable
	{
		// Token: 0x06001E46 RID: 7750 RVA: 0x00069328 File Offset: 0x00067528
		public PropertyTable(HeaderBlock headerBlock) : base(headerBlock)
		{
			this._bigBigBlockSize = headerBlock.BigBlockSize;
			this._blocks = null;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x00069344 File Offset: 0x00067544
		public PropertyTable(HeaderBlock headerBlock, RawDataBlockList blockList) : base(headerBlock, PropertyFactory.ConvertToProperties(blockList.FetchBlocks(headerBlock.PropertyStart, -1)))
		{
			this._bigBigBlockSize = headerBlock.BigBlockSize;
			this._blocks = null;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x00069374 File Offset: 0x00067574
		public void PreWrite()
		{
			List<Property> list = new List<Property>(this._properties.Count);
			for (int i = 0; i < this._properties.Count; i++)
			{
				list.Add(this._properties[i]);
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].Index = j;
			}
			this._blocks = PropertyBlock.CreatePropertyBlockArray(this._bigBigBlockSize, list);
			for (int k = 0; k < list.Count; k++)
			{
				list[k].PreWrite();
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x00069407 File Offset: 0x00067607
		public override int CountBlocks
		{
			get
			{
				if (this._blocks != null)
				{
					return this._blocks.Length;
				}
				return 0;
			}
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0006941C File Offset: 0x0006761C
		public void WriteBlocks(Stream stream)
		{
			if (this._blocks != null)
			{
				for (int i = 0; i < this._blocks.Length; i++)
				{
					this._blocks[i].WriteBlocks(stream);
				}
			}
		}

		// Token: 0x040010F9 RID: 4345
		private POIFSBigBlockSize _bigBigBlockSize;

		// Token: 0x040010FA RID: 4346
		private BlockWritable[] _blocks;
	}
}
