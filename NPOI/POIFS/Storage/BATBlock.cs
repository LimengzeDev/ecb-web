using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000322 RID: 802
	public class BATBlock : BigBlock
	{
		// Token: 0x06001E53 RID: 7763 RVA: 0x000694BC File Offset: 0x000676BC
		protected BATBlock()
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

		// Token: 0x06001E54 RID: 7764 RVA: 0x00069534 File Offset: 0x00067734
		protected BATBlock(POIFSBigBlockSize bigBlockSize) : base(bigBlockSize)
		{
			int batentriesPerBlock = bigBlockSize.GetBATEntriesPerBlock();
			this._values = new int[batentriesPerBlock];
			this._has_free_sectors = true;
			for (int i = 0; i < this._values.Length; i++)
			{
				this._values[i] = -1;
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x00069580 File Offset: 0x00067780
		protected BATBlock(POIFSBigBlockSize bigBlockSize, int[] entries, int start_index, int end_index) : this(bigBlockSize)
		{
			for (int i = start_index; i < end_index; i++)
			{
				this._values[i - start_index] = entries[i];
			}
			if (end_index - start_index == this._values.Length)
			{
				this.RecomputeFree();
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000695C4 File Offset: 0x000677C4
		private void RecomputeFree()
		{
			bool has_free_sectors = false;
			for (int i = 0; i < this._values.Length; i++)
			{
				if (this._values[i] == -1)
				{
					has_free_sectors = true;
					break;
				}
			}
			this._has_free_sectors = has_free_sectors;
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000695FC File Offset: 0x000677FC
		public static BATBlock CreateBATBlock(POIFSBigBlockSize bigBlockSize, BinaryReader data)
		{
			BATBlock batblock = new BATBlock(bigBlockSize);
			byte[] array = new byte[4];
			for (int i = 0; i < batblock._values.Length; i++)
			{
				data.Read(array, 0, array.Length);
				batblock._values[i] = LittleEndian.GetInt(array);
			}
			batblock.RecomputeFree();
			return batblock;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0006964C File Offset: 0x0006784C
		public static BATBlock CreateBATBlock(POIFSBigBlockSize bigBlockSize, ByteBuffer data)
		{
			BATBlock batblock = new BATBlock(bigBlockSize);
			byte[] array = new byte[4];
			for (int i = 0; i < batblock._values.Length; i++)
			{
				data.Read(array);
				batblock._values[i] = LittleEndian.GetInt(array);
			}
			batblock.RecomputeFree();
			return batblock;
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x00069698 File Offset: 0x00067898
		public static BATBlock CreateEmptyBATBlock(POIFSBigBlockSize bigBlockSize, bool isXBAT)
		{
			BATBlock batblock = new BATBlock(bigBlockSize);
			if (isXBAT)
			{
				batblock.SetXBATChain(bigBlockSize, -2);
			}
			return batblock;
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000696BC File Offset: 0x000678BC
		public static BATBlock[] CreateBATBlocks(POIFSBigBlockSize bigBlockSize, int[] entries)
		{
			int num = BATBlock.CalculateStorageRequirements(entries.Length);
			BATBlock[] array = new BATBlock[num];
			int num2 = 0;
			int num3 = entries.Length;
			for (int i = 0; i < entries.Length; i += BATBlock._entries_per_block)
			{
				array[num2++] = new BATBlock(bigBlockSize, entries, i, (num3 > BATBlock._entries_per_block) ? (i + BATBlock._entries_per_block) : entries.Length);
				num3 -= BATBlock._entries_per_block;
			}
			return array;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x00069724 File Offset: 0x00067924
		public static BATBlock[] CreateXBATBlocks(POIFSBigBlockSize bigBlockSize, int[] entries, int startBlock)
		{
			int num = BATBlock.CalculateXBATStorageRequirements(entries.Length);
			BATBlock[] array = new BATBlock[num];
			int i = 0;
			int num2 = entries.Length;
			if (num != 0)
			{
				for (int j = 0; j < entries.Length; j += BATBlock._entries_per_xbat_block)
				{
					array[i++] = new BATBlock(bigBlockSize, entries, j, (num2 > BATBlock._entries_per_xbat_block) ? (j + BATBlock._entries_per_xbat_block) : entries.Length);
					num2 -= BATBlock._entries_per_xbat_block;
				}
				for (i = 0; i < array.Length - 1; i++)
				{
					array[i].SetXBATChain(bigBlockSize, startBlock + i + 1);
				}
				array[i].SetXBATChain(bigBlockSize, -2);
			}
			return array;
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000697B7 File Offset: 0x000679B7
		public static int CalculateStorageRequirements(int entryCount)
		{
			return (entryCount + BATBlock._entries_per_block - 1) / BATBlock._entries_per_block;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000697C8 File Offset: 0x000679C8
		public static int CalculateStorageRequirements(POIFSBigBlockSize bigBlockSize, int entryCount)
		{
			int batentriesPerBlock = bigBlockSize.GetBATEntriesPerBlock();
			return (entryCount + batentriesPerBlock - 1) / batentriesPerBlock;
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x000697E3 File Offset: 0x000679E3
		public static int CalculateXBATStorageRequirements(int entryCount)
		{
			return (entryCount + BATBlock._entries_per_xbat_block - 1) / BATBlock._entries_per_xbat_block;
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000697F4 File Offset: 0x000679F4
		public static int CalculateXBATStorageRequirements(POIFSBigBlockSize bigBlockSize, int entryCount)
		{
			int xbatentriesPerBlock = bigBlockSize.GetXBATEntriesPerBlock();
			return (entryCount + xbatentriesPerBlock - 1) / xbatentriesPerBlock;
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x00069810 File Offset: 0x00067A10
		public static long CalculateMaximumSize(POIFSBigBlockSize bigBlockSize, int numBATs)
		{
			long num = 1L;
			num += (long)(numBATs * bigBlockSize.GetBATEntriesPerBlock());
			return num * (long)bigBlockSize.GetBigBlockSize();
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x00069835 File Offset: 0x00067A35
		public static long CalculateMaximumSize(HeaderBlock header)
		{
			return BATBlock.CalculateMaximumSize(header.BigBlockSize, header.BATCount);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00069848 File Offset: 0x00067A48
		public static BATBlockAndIndex GetBATBlockAndIndex(int offset, HeaderBlock header, List<BATBlock> bats)
		{
			POIFSBigBlockSize bigBlockSize = header.BigBlockSize;
			int index = (int)Math.Floor(1.0 * (double)offset / (double)bigBlockSize.GetBATEntriesPerBlock());
			int index2 = offset % bigBlockSize.GetBATEntriesPerBlock();
			return new BATBlockAndIndex(index2, bats[index]);
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x00069890 File Offset: 0x00067A90
		public static BATBlockAndIndex GetSBATBlockAndIndex(int offset, HeaderBlock header, List<BATBlock> sbats)
		{
			POIFSBigBlockSize bigBlockSize = header.BigBlockSize;
			int index = (int)Math.Floor(1.0 * (double)offset / (double)bigBlockSize.GetBATEntriesPerBlock());
			int index2 = offset % bigBlockSize.GetBATEntriesPerBlock();
			return new BATBlockAndIndex(index2, sbats[index]);
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001E64 RID: 7780 RVA: 0x000698D5 File Offset: 0x00067AD5
		public static int EntriesPerBlock
		{
			get
			{
				return BATBlock._entries_per_block;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x000698DC File Offset: 0x00067ADC
		public static int EntriesPerXBATBlock
		{
			get
			{
				return BATBlock._entries_per_xbat_block;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001E66 RID: 7782 RVA: 0x000698E3 File Offset: 0x00067AE3
		public static int XBATChainOffset
		{
			get
			{
				return BATBlock._xbat_chain_offset;
			}
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000698EA File Offset: 0x00067AEA
		private void SetXBATChain(int chainIndex)
		{
			this._fields[BATBlock._entries_per_xbat_block].Set(chainIndex, this._data);
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x00069904 File Offset: 0x00067B04
		private void SetXBATChain(POIFSBigBlockSize bigBlockSize, int chainIndex)
		{
			int xbatentriesPerBlock = bigBlockSize.GetXBATEntriesPerBlock();
			this._values[xbatentriesPerBlock] = chainIndex;
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x00069921 File Offset: 0x00067B21
		public bool HasFreeSectors
		{
			get
			{
				return this._has_free_sectors;
			}
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0006992C File Offset: 0x00067B2C
		public int GetValueAt(int relativeOffset)
		{
			if (relativeOffset >= this._values.Length)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"Unable to fetch offset ",
					relativeOffset,
					" as the BAT only contains ",
					this._values.Length,
					" entries"
				}));
			}
			return this._values[relativeOffset];
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x00069990 File Offset: 0x00067B90
		public void SetValueAt(int relativeOffset, int value)
		{
			int num = this._values[relativeOffset];
			this._values[relativeOffset] = value;
			if (value == -1)
			{
				this._has_free_sectors = true;
				return;
			}
			if (num == -1)
			{
				this.RecomputeFree();
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x000699C5 File Offset: 0x00067BC5
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x000699CD File Offset: 0x00067BCD
		public int OurBlockIndex
		{
			get
			{
				return this.ourBlockIndex;
			}
			set
			{
				this.ourBlockIndex = value;
			}
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000699D8 File Offset: 0x00067BD8
		private BATBlock(int[] entries, int start_index, int end_index) : this()
		{
			for (int i = start_index; i < end_index; i++)
			{
				this._fields[i - start_index].Set(entries[i], this._data);
			}
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x00069A0F File Offset: 0x00067C0F
		public void WriteData(ByteBuffer block)
		{
			block.Write(this.Serialize());
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x00069A20 File Offset: 0x00067C20
		public override void WriteData(Stream stream)
		{
			byte[] array = this.Serialize();
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00069A40 File Offset: 0x00067C40
		public void WriteData(byte[] block)
		{
			byte[] array = this.Serialize();
			for (int i = 0; i < array.Length; i++)
			{
				block[i] = array[i];
			}
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00069A68 File Offset: 0x00067C68
		private byte[] Serialize()
		{
			byte[] array = new byte[this.bigBlockSize.GetBigBlockSize()];
			int num = 0;
			for (int i = 0; i < this._values.Length; i++)
			{
				LittleEndian.PutInt(array, num, this._values[i]);
				num += 4;
			}
			return array;
		}

		// Token: 0x040010FD RID: 4349
		private static int _entries_per_block = 128;

		// Token: 0x040010FE RID: 4350
		private static int _entries_per_xbat_block = BATBlock._entries_per_block - 1;

		// Token: 0x040010FF RID: 4351
		private static int _xbat_chain_offset = BATBlock._entries_per_xbat_block * 4;

		// Token: 0x04001100 RID: 4352
		private static byte _default_value = byte.MaxValue;

		// Token: 0x04001101 RID: 4353
		private IntegerField[] _fields;

		// Token: 0x04001102 RID: 4354
		private byte[] _data;

		// Token: 0x04001103 RID: 4355
		private int[] _values;

		// Token: 0x04001104 RID: 4356
		private bool _has_free_sectors;

		// Token: 0x04001105 RID: 4357
		private int ourBlockIndex;
	}
}
