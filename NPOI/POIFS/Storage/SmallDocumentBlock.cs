using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000333 RID: 819
	public class SmallDocumentBlock : BlockWritable, ListManagedBlock
	{
		// Token: 0x06001EE0 RID: 7904 RVA: 0x0006B0E4 File Offset: 0x000692E4
		public SmallDocumentBlock(POIFSBigBlockSize bigBlockSize, byte[] data, int index)
		{
			this._bigBlockSize = bigBlockSize;
			SmallDocumentBlock._blocks_per_big_block = SmallDocumentBlock.GetBlocksPerBigBlock(bigBlockSize);
			this._data = new byte[64];
			Array.Copy(data, index * 64, this._data, 0, 64);
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x0006B11E File Offset: 0x0006931E
		public SmallDocumentBlock(POIFSBigBlockSize bigBlockSize)
		{
			this._bigBlockSize = bigBlockSize;
			SmallDocumentBlock._blocks_per_big_block = SmallDocumentBlock.GetBlocksPerBigBlock(bigBlockSize);
			this._data = new byte[64];
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x0006B145 File Offset: 0x00069345
		private static int GetBlocksPerBigBlock(POIFSBigBlockSize bigBlockSize)
		{
			return bigBlockSize.GetBigBlockSize() / 64;
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x0006B150 File Offset: 0x00069350
		public static SmallDocumentBlock[] Convert(POIFSBigBlockSize bigBlockSize, byte[] array, int size)
		{
			SmallDocumentBlock[] array2 = new SmallDocumentBlock[(size + 64 - 1) / 64];
			int num = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new SmallDocumentBlock(bigBlockSize);
				if (num < array.Length)
				{
					int num2 = Math.Min(64, array.Length - num);
					Array.Copy(array, num, array2[i]._data, 0, num2);
					if (num2 != 64)
					{
						for (int j = num2; j < 64; j++)
						{
							array2[i]._data[j] = byte.MaxValue;
						}
					}
				}
				else
				{
					for (int k = 0; k < array2[i]._data.Length; k++)
					{
						array2[i]._data[k] = byte.MaxValue;
					}
				}
				num += 64;
			}
			return array2;
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x0006B208 File Offset: 0x00069408
		public static int Fill(POIFSBigBlockSize bigBlockSize, IList blocks)
		{
			int blocksPerBigBlock = SmallDocumentBlock.GetBlocksPerBigBlock(bigBlockSize);
			int i = blocks.Count;
			int num = (i + blocksPerBigBlock - 1) / blocksPerBigBlock;
			int num2 = num * blocksPerBigBlock;
			while (i < num2)
			{
				blocks.Add(SmallDocumentBlock.MakeEmptySmallDocumentBlock(bigBlockSize));
				i++;
			}
			return num;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x0006B248 File Offset: 0x00069448
		public static SmallDocumentBlock[] Convert(POIFSBigBlockSize bigBlocksSize, BlockWritable[] store, int size)
		{
			SmallDocumentBlock[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				for (int i = 0; i < store.Length; i++)
				{
					store[i].WriteBlocks(memoryStream);
				}
				byte[] data = memoryStream.ToArray();
				SmallDocumentBlock[] array = new SmallDocumentBlock[SmallDocumentBlock.ConvertToBlockCount(size)];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = new SmallDocumentBlock(bigBlocksSize, data, j);
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x0006B2C8 File Offset: 0x000694C8
		public static List<SmallDocumentBlock> Extract(POIFSBigBlockSize bigBlockSize, ListManagedBlock[] blocks)
		{
			int blocksPerBigBlock = SmallDocumentBlock.GetBlocksPerBigBlock(bigBlockSize);
			List<SmallDocumentBlock> list = new List<SmallDocumentBlock>();
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				for (int j = 0; j < blocksPerBigBlock; j++)
				{
					list.Add(new SmallDocumentBlock(bigBlockSize, data, j));
				}
			}
			return list;
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x0006B31C File Offset: 0x0006951C
		public static void Read(BlockWritable[] blocks, byte[] buffer, int offset)
		{
			int num = offset / 64;
			int num2 = offset % 64;
			int num3 = (offset + buffer.Length - 1) / 64;
			if (num == num3)
			{
				Array.Copy(((SmallDocumentBlock)blocks[num])._data, num2, buffer, 0, buffer.Length);
				return;
			}
			int num4 = 0;
			Array.Copy(((SmallDocumentBlock)blocks[num])._data, num2, buffer, num4, 64 - num2);
			num4 += 64 - num2;
			for (int i = num + 1; i < num3; i++)
			{
				Array.Copy(((SmallDocumentBlock)blocks[i])._data, 0, buffer, num4, 64);
				num4 += 64;
			}
			Array.Copy(((SmallDocumentBlock)blocks[num3])._data, 0, buffer, num4, buffer.Length - num4);
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x0006B3C8 File Offset: 0x000695C8
		public static DataInputBlock GetDataInputBlock(SmallDocumentBlock[] blocks, int offset)
		{
			int num = offset >> 6;
			int startOffset = offset & 63;
			return new DataInputBlock(blocks[num]._data, startOffset);
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x0006B3EC File Offset: 0x000695EC
		public static int CalcSize(int size)
		{
			return size * 64;
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x0006B3F4 File Offset: 0x000695F4
		private static SmallDocumentBlock MakeEmptySmallDocumentBlock(POIFSBigBlockSize bigBlockSize)
		{
			SmallDocumentBlock smallDocumentBlock = new SmallDocumentBlock(bigBlockSize);
			for (int i = 0; i < smallDocumentBlock._data.Length; i++)
			{
				smallDocumentBlock._data[i] = byte.MaxValue;
			}
			return smallDocumentBlock;
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x0006B429 File Offset: 0x00069629
		private static int ConvertToBlockCount(int size)
		{
			return (size + 64 - 1) / 64;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x0006B434 File Offset: 0x00069634
		public void WriteBlocks(Stream stream)
		{
			stream.Write(this._data, 0, this._data.Length);
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x0006B44B File Offset: 0x0006964B
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001EEE RID: 7918 RVA: 0x0006B453 File Offset: 0x00069653
		public POIFSBigBlockSize BigBlockSize
		{
			get
			{
				return this._bigBlockSize;
			}
		}

		// Token: 0x0400112B RID: 4395
		private const int BLOCK_SHIFT = 6;

		// Token: 0x0400112C RID: 4396
		private const byte _default_fill = 255;

		// Token: 0x0400112D RID: 4397
		private const int _block_size = 64;

		// Token: 0x0400112E RID: 4398
		private const int BLOCK_MASK = 63;

		// Token: 0x0400112F RID: 4399
		private byte[] _data;

		// Token: 0x04001130 RID: 4400
		private static int _blocks_per_big_block = 8;

		// Token: 0x04001131 RID: 4401
		private POIFSBigBlockSize _bigBlockSize;
	}
}
