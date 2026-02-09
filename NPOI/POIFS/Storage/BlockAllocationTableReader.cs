using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000324 RID: 804
	public class BlockAllocationTableReader
	{
		// Token: 0x06001E77 RID: 7799 RVA: 0x00069B04 File Offset: 0x00067D04
		public BlockAllocationTableReader(POIFSBigBlockSize bigBlockSizse, int block_count, int[] block_array, int xbat_count, int xbat_index, BlockList raw_block_list) : this(bigBlockSizse)
		{
			BlockAllocationTableReader.SanityCheckBlockCount(block_count);
			RawDataBlock[] array = new RawDataBlock[block_count];
			int num = Math.Min(block_count, block_array.Length);
			int i;
			for (i = 0; i < num; i++)
			{
				int num2 = block_array[i];
				if (num2 > raw_block_list.BlockCount())
				{
					throw new IOException(string.Concat(new object[]
					{
						"Your file contains ",
						raw_block_list.BlockCount(),
						" sectors, but the initial DIFAT array at index ",
						i,
						" referenced block # ",
						num2,
						". This isn't allowed and  your file is corrupt"
					}));
				}
				array[i] = (RawDataBlock)raw_block_list.Remove(num2);
			}
			if (i < block_count)
			{
				if (xbat_index < 0)
				{
					throw new IOException("BAT count exceeds limit, yet XBAT index indicates no valid entries");
				}
				int num3 = xbat_index;
				int entriesPerXBATBlock = BATBlock.EntriesPerXBATBlock;
				int xbatchainOffset = BATBlock.XBATChainOffset;
				for (int j = 0; j < xbat_count; j++)
				{
					num = Math.Min(block_count - i, entriesPerXBATBlock);
					byte[] data = raw_block_list.Remove(num3).Data;
					int num4 = 0;
					for (int k = 0; k < num; k++)
					{
						array[i++] = (RawDataBlock)raw_block_list.Remove(LittleEndian.GetInt(data, num4));
						num4 += 4;
					}
					num3 = LittleEndian.GetInt(data, xbatchainOffset);
					if (num3 == -2)
					{
						break;
					}
				}
			}
			if (i != block_count)
			{
				throw new IOException("Could not find all blocks");
			}
			this.SetEntries((ListManagedBlock[])array, raw_block_list);
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x00069C71 File Offset: 0x00067E71
		public BlockAllocationTableReader(POIFSBigBlockSize bigBlockSize, ListManagedBlock[] blocks, BlockList raw_block_list) : this(bigBlockSize)
		{
			this.SetEntries(blocks, raw_block_list);
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x00069C82 File Offset: 0x00067E82
		public BlockAllocationTableReader(POIFSBigBlockSize bigBlockSize)
		{
			this.bigBlockSize = bigBlockSize;
			this._entries = new List<int>();
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x00069C9C File Offset: 0x00067E9C
		public ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock, BlockList blockList)
		{
			List<ListManagedBlock> list = new List<ListManagedBlock>();
			int num = startBlock;
			bool flag = true;
			while (num != -2)
			{
				try
				{
					ListManagedBlock item = blockList.Remove(num);
					list.Add(item);
					num = this._entries[num];
					flag = false;
				}
				catch (Exception)
				{
					if (num == headerPropertiesStartBlock)
					{
						BlockAllocationTableReader._logger.Log(5, "Warning, header block comes after data blocks in POIFS block listing");
						num = -2;
					}
					else
					{
						if (num != 0 || !flag)
						{
							throw;
						}
						BlockAllocationTableReader._logger.Log(5, "Warning, incorrectly terminated empty data blocks in POIFS block listing (should end at -2, ended at 0)");
						num = -2;
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x00069D30 File Offset: 0x00067F30
		public bool IsUsed(int index)
		{
			bool result = false;
			try
			{
				result = (this._entries[index] != -1);
			}
			catch (IndexOutOfRangeException)
			{
			}
			return result;
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x00069D68 File Offset: 0x00067F68
		public int GetNextBlockIndex(int index)
		{
			if (this.IsUsed(index))
			{
				return this._entries[index];
			}
			throw new IOException("index " + index + " is unused");
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x00069D9C File Offset: 0x00067F9C
		private void SetEntries(ListManagedBlock[] blocks, BlockList raw_blocks)
		{
			int batentriesPerBlock = this.bigBlockSize.GetBATEntriesPerBlock();
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				int num = 0;
				for (int j = 0; j < batentriesPerBlock; j++)
				{
					int @int = LittleEndian.GetInt(data, num);
					if (@int == -1)
					{
						raw_blocks.Zap(this._entries.Count);
					}
					this._entries.Add(@int);
					num += 4;
				}
				blocks[i] = null;
			}
			raw_blocks.BAT = this;
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x00069E1C File Offset: 0x0006801C
		public static void SanityCheckBlockCount(int block_count)
		{
			if (block_count <= 0)
			{
				throw new IOException("Illegal block count; minimum count is 1, got " + block_count + " instead");
			}
			if (block_count > 65535)
			{
				throw new IOException(string.Concat(new object[]
				{
					"Block count ",
					block_count,
					" is too high. POI maximum is ",
					65535,
					"."
				}));
			}
		}

		// Token: 0x04001108 RID: 4360
		private const int MAX_BLOCK_COUNT = 65535;

		// Token: 0x04001109 RID: 4361
		private static POILogger _logger = POILogFactory.GetLogger(typeof(BlockAllocationTableReader));

		// Token: 0x0400110A RID: 4362
		private List<int> _entries;

		// Token: 0x0400110B RID: 4363
		private POIFSBigBlockSize bigBlockSize;
	}
}
