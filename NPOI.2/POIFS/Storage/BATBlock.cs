using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000385 RID: 901
	public class BATBlock : BigBlock
	{
		// Token: 0x06002169 RID: 8553 RVA: 0x000620F1 File Offset: 0x000602F1
		public override void Dispose()
		{
			this._data = null;
			this._fields = null;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x00062104 File Offset: 0x00060304
		private BATBlock()
		{
			this._data = new byte[512];
			for (int i = 0; i < this._data.Length; i++)
			{
				this._data[i] = BATBlock._default_value;
			}
			this._fields = new IntegerField[BATBlock._entries_per_block];
			int num = 0;
			for (int j = 0; j < BATBlock._entries_per_block; j++)
			{
				this._fields[j] = new IntegerField(num);
				num += 4;
			}
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0006217C File Offset: 0x0006037C
		public static BATBlock[] CreateBATBlocks(int[] entries)
		{
			int num = BATBlock.CalculateStorageRequirements(entries.Length);
			BATBlock[] array = new BATBlock[num];
			int num2 = 0;
			int num3 = entries.Length;
			for (int i = 0; i < entries.Length; i += BATBlock._entries_per_block)
			{
				array[num2++] = new BATBlock(entries, i, (num3 > BATBlock._entries_per_block) ? (i + BATBlock._entries_per_block) : entries.Length);
				num3 -= BATBlock._entries_per_block;
			}
			return array;
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000621E4 File Offset: 0x000603E4
		public static BATBlock[] CreateXBATBlocks(int[] entries, int startBlock)
		{
			int num = BATBlock.CalculateXBATStorageRequirements(entries.Length);
			BATBlock[] array = new BATBlock[num];
			int i = 0;
			int num2 = entries.Length;
			if (num != 0)
			{
				for (int j = 0; j < entries.Length; j += BATBlock._entries_per_xbat_block)
				{
					array[i++] = new BATBlock(entries, j, (num2 > BATBlock._entries_per_xbat_block) ? (j + BATBlock._entries_per_xbat_block) : entries.Length);
					num2 -= BATBlock._entries_per_xbat_block;
				}
				for (i = 0; i < array.Length - 1; i++)
				{
					array[i].XBATChain = startBlock + i + 1;
				}
				array[i].XBATChain = -2;
			}
			return array;
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x00062274 File Offset: 0x00060474
		public static int CalculateStorageRequirements(int entryCount)
		{
			return (entryCount + BATBlock._entries_per_block - 1) / BATBlock._entries_per_block;
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x00062285 File Offset: 0x00060485
		public static int CalculateXBATStorageRequirements(int entryCount)
		{
			return (entryCount + BATBlock._entries_per_xbat_block - 1) / BATBlock._entries_per_xbat_block;
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x00062296 File Offset: 0x00060496
		public static int EntriesPerBlock
		{
			get
			{
				return BATBlock._entries_per_block;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x0006229D File Offset: 0x0006049D
		public static int EntriesPerXBATBlock
		{
			get
			{
				return BATBlock._entries_per_xbat_block;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000622A4 File Offset: 0x000604A4
		public static int XBATChainOffset
		{
			get
			{
				return BATBlock._xbat_chain_offset;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x000622AB File Offset: 0x000604AB
		private int XBATChain
		{
			set
			{
				this._fields[BATBlock._entries_per_xbat_block].Set(value, this._data);
			}
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x000622C8 File Offset: 0x000604C8
		private BATBlock(int[] entries, int start_index, int end_index) : this()
		{
			for (int i = start_index; i < end_index; i++)
			{
				this._fields[i - start_index].Set(entries[i], this._data);
			}
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000622FF File Offset: 0x000604FF
		internal override void WriteData(Stream stream)
		{
			base.WriteData(stream, this._data);
		}

		// Token: 0x04000FEB RID: 4075
		private static int _entries_per_block = 128;

		// Token: 0x04000FEC RID: 4076
		private static int _entries_per_xbat_block = BATBlock._entries_per_block - 1;

		// Token: 0x04000FED RID: 4077
		private static int _xbat_chain_offset = BATBlock._entries_per_xbat_block * 4;

		// Token: 0x04000FEE RID: 4078
		private static byte _default_value = byte.MaxValue;

		// Token: 0x04000FEF RID: 4079
		private IntegerField[] _fields;

		// Token: 0x04000FF0 RID: 4080
		private byte[] _data;
	}
}
