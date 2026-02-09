using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200034C RID: 844
	public class BlockAllocationTableReader
	{
		// Token: 0x06001FAE RID: 8110 RVA: 0x0005BC08 File Offset: 0x00059E08
		public BlockAllocationTableReader(int block_count, int[] block_array, int xbat_count, int xbat_index, BlockList raw_block_list) : this()
		{
			if (block_count <= 0)
			{
				throw new IOException("Illegal block count; minimum count is 1, got " + block_count + " instead");
			}
			RawDataBlock[] array = new RawDataBlock[block_count];
			int num = Math.Min(block_count, block_array.Length);
			int i;
			for (i = 0; i < num; i++)
			{
				array[i] = (RawDataBlock)raw_block_list.Remove(block_array[i]);
			}
			if (i < block_count)
			{
				if (xbat_index < 0)
				{
					throw new IOException("BAT count exceeds limit, yet XBAT index indicates no valid entries");
				}
				int num2 = xbat_index;
				int entriesPerXBATBlock = BATBlock.EntriesPerXBATBlock;
				int xbatchainOffset = BATBlock.XBATChainOffset;
				for (int j = 0; j < xbat_count; j++)
				{
					num = Math.Min(block_count - i, entriesPerXBATBlock);
					byte[] data = raw_block_list.Remove(num2).Data;
					int num3 = 0;
					for (int k = 0; k < num; k++)
					{
						array[i++] = (RawDataBlock)raw_block_list.Remove(LittleEndian.GetInt(data, num3));
						num3 += 4;
					}
					num2 = LittleEndian.GetInt(data, xbatchainOffset);
					if (num2 == -2)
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

		// Token: 0x06001FAF RID: 8111 RVA: 0x0005BD1C File Offset: 0x00059F1C
		public BlockAllocationTableReader(ListManagedBlock[] blocks, BlockList raw_block_list) : this()
		{
			this.SetEntries(blocks, raw_block_list);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x0005BD2C File Offset: 0x00059F2C
		public BlockAllocationTableReader()
		{
			this._entries = new List<int>();
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0005BD40 File Offset: 0x00059F40
		public ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock, BlockList blockList)
		{
			IList list = new ArrayList();
			int num = startBlock;
			bool flag = true;
			while (num != -2)
			{
				try
				{
					list.Add(blockList.Remove(num));
					num = this._entries[num];
					flag = false;
				}
				catch (Exception)
				{
					if (num == headerPropertiesStartBlock)
					{
						Console.Error.WriteLine("Warning, header block comes after data blocks in POIFS block listing");
						num = -2;
					}
					else
					{
						if (num != 0 || !flag)
						{
							throw;
						}
						Console.Error.WriteLine("Warning, incorrectly terminated empty data blocks in POIFS block listing (should end at -2, ended at 0)");
						num = -2;
					}
				}
			}
			ListManagedBlock[] array = new ListManagedBlock[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0005BDDC File Offset: 0x00059FDC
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

		// Token: 0x06001FB3 RID: 8115 RVA: 0x0005BE14 File Offset: 0x0005A014
		public int GetNextBlockIndex(int index)
		{
			if (this.IsUsed(index))
			{
				return this._entries[index];
			}
			throw new IOException("index " + index + " is unused");
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x0005BE48 File Offset: 0x0005A048
		private void SetEntries(ListManagedBlock[] blocks, BlockList raw_blocks)
		{
			int entriesPerBlock = BATBlock.EntriesPerBlock;
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				int num = 0;
				for (int j = 0; j < entriesPerBlock; j++)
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

		// Token: 0x04000F5B RID: 3931
		private List<int> _entries;
	}
}
