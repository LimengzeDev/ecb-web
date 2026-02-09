using System;
using System.Collections;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x020002B8 RID: 696
	public class SmallDocumentBlock : BlockWritable, ListManagedBlock
	{
		// Token: 0x06001956 RID: 6486 RVA: 0x00047014 File Offset: 0x00045214
		private SmallDocumentBlock(byte[] data, int index) : this()
		{
			Array.Copy(data, index * SmallDocumentBlock._block_size, this._data, 0, SmallDocumentBlock._block_size);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00047035 File Offset: 0x00045235
		private SmallDocumentBlock()
		{
			this._data = new byte[SmallDocumentBlock._block_size];
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00047050 File Offset: 0x00045250
		public static SmallDocumentBlock[] Convert(byte[] array, int size)
		{
			SmallDocumentBlock[] array2 = new SmallDocumentBlock[(size + SmallDocumentBlock._block_size - 1) / SmallDocumentBlock._block_size];
			int num = 0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new SmallDocumentBlock();
				if (num < array.Length)
				{
					int num2 = Math.Min(SmallDocumentBlock._block_size, array.Length - num);
					Array.Copy(array, num, array2[i]._data, 0, num2);
					if (num2 != SmallDocumentBlock._block_size)
					{
						for (int j = (num2 > 0) ? (num2 - 1) : num2; j < 64; j++)
						{
							array2[i]._data[j] = SmallDocumentBlock._default_fill;
						}
					}
				}
				else
				{
					for (int k = 0; k < array2[i]._data.Length; k++)
					{
						array2[i]._data[k] = SmallDocumentBlock._default_fill;
					}
				}
				num += SmallDocumentBlock._block_size;
			}
			return array2;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00047120 File Offset: 0x00045320
		public static int Fill(IList blocks)
		{
			int i = blocks.Count;
			int num = (i + SmallDocumentBlock._blocks_per_big_block - 1) / SmallDocumentBlock._blocks_per_big_block;
			int num2 = num * SmallDocumentBlock._blocks_per_big_block;
			while (i < num2)
			{
				blocks.Add(SmallDocumentBlock.MakeEmptySmallDocumentBlock());
				i++;
			}
			return num;
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x00047164 File Offset: 0x00045364
		public static SmallDocumentBlock[] Convert(BlockWritable[] store, int size)
		{
			MemoryStream memoryStream = new MemoryStream();
			for (int i = 0; i < store.Length; i++)
			{
				store[i].WriteBlocks(memoryStream);
			}
			byte[] data = memoryStream.ToArray();
			SmallDocumentBlock[] array = new SmallDocumentBlock[SmallDocumentBlock.ConvertToBlockCount(size)];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = new SmallDocumentBlock(data, j);
			}
			return array;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000471C0 File Offset: 0x000453C0
		public static IList Extract(ListManagedBlock[] blocks)
		{
			IList list = new ArrayList();
			for (int i = 0; i < blocks.Length; i++)
			{
				byte[] data = blocks[i].Data;
				for (int j = 0; j < SmallDocumentBlock._blocks_per_big_block; j++)
				{
					list.Add(new SmallDocumentBlock(data, j));
				}
			}
			return list;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0004720C File Offset: 0x0004540C
		public static void Read(BlockWritable[] blocks, byte[] buffer, int offset)
		{
			int num = offset / SmallDocumentBlock._block_size;
			int num2 = offset % SmallDocumentBlock._block_size;
			int num3 = (offset + buffer.Length - 1) / SmallDocumentBlock._block_size;
			if (num == num3)
			{
				Array.Copy(((SmallDocumentBlock)blocks[num])._data, num2, buffer, 0, buffer.Length);
				return;
			}
			int num4 = 0;
			Array.Copy(((SmallDocumentBlock)blocks[num])._data, num2, buffer, num4, SmallDocumentBlock._block_size - num2);
			num4 += SmallDocumentBlock._block_size - num2;
			for (int i = num + 1; i < num3; i++)
			{
				Array.Copy(((SmallDocumentBlock)blocks[i])._data, 0, buffer, num4, SmallDocumentBlock._block_size);
				num4 += SmallDocumentBlock._block_size;
			}
			Array.Copy(((SmallDocumentBlock)blocks[num3])._data, 0, buffer, num4, buffer.Length - num4);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x000472CB File Offset: 0x000454CB
		public static int CalcSize(int size)
		{
			return size * SmallDocumentBlock._block_size;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x000472D4 File Offset: 0x000454D4
		private static SmallDocumentBlock MakeEmptySmallDocumentBlock()
		{
			SmallDocumentBlock smallDocumentBlock = new SmallDocumentBlock();
			for (int i = 0; i < smallDocumentBlock._data.Length; i++)
			{
				smallDocumentBlock._data[i] = SmallDocumentBlock._default_fill;
			}
			return smallDocumentBlock;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00047308 File Offset: 0x00045508
		private static int ConvertToBlockCount(int size)
		{
			return (size + SmallDocumentBlock._block_size - 1) / SmallDocumentBlock._block_size;
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00047319 File Offset: 0x00045519
		public void WriteBlocks(Stream stream)
		{
			stream.Write(this._data, 0, this._data.Length);
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x00047330 File Offset: 0x00045530
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x04000C04 RID: 3076
		private byte[] _data;

		// Token: 0x04000C05 RID: 3077
		private static byte _default_fill = byte.MaxValue;

		// Token: 0x04000C06 RID: 3078
		private static int _block_size = 64;

		// Token: 0x04000C07 RID: 3079
		private static int _blocks_per_big_block = 512 / SmallDocumentBlock._block_size;
	}
}
