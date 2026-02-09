using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000070 RID: 112
	public class HeaderBlockWriter : BigBlock
	{
		// Token: 0x06000376 RID: 886 RVA: 0x00008A00 File Offset: 0x00006C00
		public override void Dispose()
		{
			this._data = null;
			this._bat_count = null;
			this._property_start = null;
			this._sbat_start = null;
			this._sbat_block_count = null;
			this._xbat_count = null;
			this._xbat_start = null;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00008A34 File Offset: 0x00006C34
		public HeaderBlockWriter()
		{
			this._data = new byte[512];
			for (int i = 0; i < this._data.Length; i++)
			{
				this._data[i] = HeaderBlockWriter._default_value;
			}
			new LongField(0, -2226271756974174256L, this._data);
			new IntegerField(8, 0, this._data);
			new IntegerField(12, 0, this._data);
			new IntegerField(16, 0, this._data);
			new IntegerField(20, 0, this._data);
			new ShortField(24, 59, ref this._data);
			new ShortField(26, 3, ref this._data);
			new ShortField(28, -2, ref this._data);
			new ShortField(30, 9, ref this._data);
			new IntegerField(32, 6, this._data);
			new IntegerField(36, 0, this._data);
			new IntegerField(40, 0, this._data);
			this._bat_count = new IntegerField(44, 0, this._data);
			this._property_start = new IntegerField(48, -2, this._data);
			new IntegerField(52, 0, this._data);
			new IntegerField(56, 4096, this._data);
			this._sbat_start = new IntegerField(60, -2, this._data);
			this._sbat_block_count = new IntegerField(64, 0, this._data);
			this._xbat_start = new IntegerField(68, -2, this._data);
			this._xbat_count = new IntegerField(72, 0, this._data);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00008BD4 File Offset: 0x00006DD4
		public BATBlock[] SetBATBlocks(int blockCount, int startBlock)
		{
			this._bat_count.Set(blockCount, this._data);
			int num = Math.Min(blockCount, 109);
			int num2 = 76;
			for (int i = 0; i < num; i++)
			{
				new IntegerField(num2, startBlock + i, this._data);
				num2 += 4;
			}
			BATBlock[] array2;
			if (blockCount > 109)
			{
				int num3 = blockCount - 109;
				int[] array = new int[num3];
				for (int j = 0; j < num3; j++)
				{
					array[j] = startBlock + j + 109;
				}
				array2 = BATBlock.CreateXBATBlocks(array, startBlock + blockCount);
				this._xbat_start.Set(startBlock + blockCount, this._data);
			}
			else
			{
				array2 = BATBlock.CreateXBATBlocks(new int[0], 0);
				this._xbat_start.Set(-2, this._data);
			}
			this._xbat_count.Set(array2.Length, this._data);
			return array2;
		}

		// Token: 0x17000137 RID: 311
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00008CA6 File Offset: 0x00006EA6
		public int PropertyStart
		{
			set
			{
				this._property_start.Set(value, this._data);
			}
		}

		// Token: 0x17000138 RID: 312
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00008CBA File Offset: 0x00006EBA
		public int SBATStart
		{
			set
			{
				this._sbat_start.Set(value, this._data);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00008CCE File Offset: 0x00006ECE
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00008CDB File Offset: 0x00006EDB
		public int SBATBlockCount
		{
			get
			{
				return this._sbat_block_count.Value;
			}
			set
			{
				this._sbat_block_count.Set(value, this._data);
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00008CEF File Offset: 0x00006EEF
		public static int CalculateXBATStorageRequirements(int blockCount)
		{
			if (blockCount <= 109)
			{
				return 0;
			}
			return BATBlock.CalculateXBATStorageRequirements(blockCount - 109);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00008D01 File Offset: 0x00006F01
		internal override void WriteData(Stream stream)
		{
			base.WriteData(stream, this._data);
		}

		// Token: 0x04000199 RID: 409
		private static byte _default_value = byte.MaxValue;

		// Token: 0x0400019A RID: 410
		private IntegerField _bat_count;

		// Token: 0x0400019B RID: 411
		private IntegerField _property_start;

		// Token: 0x0400019C RID: 412
		private IntegerField _sbat_start;

		// Token: 0x0400019D RID: 413
		private IntegerField _sbat_block_count;

		// Token: 0x0400019E RID: 414
		private IntegerField _xbat_start;

		// Token: 0x0400019F RID: 415
		private IntegerField _xbat_count;

		// Token: 0x040001A0 RID: 416
		private byte[] _data;
	}
}
