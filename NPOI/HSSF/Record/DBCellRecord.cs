using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000247 RID: 583
	public class DBCellRecord : StandardRecord
	{
		// Token: 0x060014EE RID: 5358 RVA: 0x0004C978 File Offset: 0x0004AB78
		public DBCellRecord()
		{
			this.field_2_cell_offsets = new short[0];
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x0004C98C File Offset: 0x0004AB8C
		public DBCellRecord(RecordInputStream in1)
		{
			this.field_1_row_offset = in1.ReadUShort();
			int remaining = in1.Remaining;
			this.field_2_cell_offsets = new short[remaining / 2];
			for (int i = 0; i < this.field_2_cell_offsets.Length; i++)
			{
				this.field_2_cell_offsets[i] = in1.ReadShort();
			}
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x0004C9E1 File Offset: 0x0004ABE1
		public DBCellRecord(int rowOffset, short[] cellOffsets)
		{
			this.field_1_row_offset = rowOffset;
			this.field_2_cell_offsets = cellOffsets;
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x0004C9F8 File Offset: 0x0004ABF8
		public void AddCellOffset(short offset)
		{
			if (this.field_2_cell_offsets == null)
			{
				this.field_2_cell_offsets = new short[1];
			}
			else
			{
				short[] destinationArray = new short[this.field_2_cell_offsets.Length + 1];
				Array.Copy(this.field_2_cell_offsets, 0, destinationArray, 0, this.field_2_cell_offsets.Length);
				this.field_2_cell_offsets = destinationArray;
			}
			this.field_2_cell_offsets[this.field_2_cell_offsets.Length - 1] = offset;
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0004CA5A File Offset: 0x0004AC5A
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x0004CA62 File Offset: 0x0004AC62
		public int RowOffset
		{
			get
			{
				return this.field_1_row_offset;
			}
			set
			{
				this.field_1_row_offset = value;
			}
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x0004CA6B File Offset: 0x0004AC6B
		public short GetCellOffsetAt(int index)
		{
			return this.field_2_cell_offsets[index];
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x0004CA75 File Offset: 0x0004AC75
		public int NumCellOffsets
		{
			get
			{
				return this.field_2_cell_offsets.Length;
			}
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x0004CA80 File Offset: 0x0004AC80
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DBCELL]\n");
			stringBuilder.Append("    .rowoffset       = ").Append(StringUtil.ToHexString(this.RowOffset)).Append("\n");
			for (int i = 0; i < this.field_2_cell_offsets.Length; i++)
			{
				stringBuilder.Append("    .cell_").Append(i).Append(" = ").Append(HexDump.ShortToHex((int)this.field_2_cell_offsets[i])).Append("\n");
			}
			stringBuilder.Append("[/DBCELL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x0004CB24 File Offset: 0x0004AD24
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_row_offset);
			for (int i = 0; i < this.field_2_cell_offsets.Length; i++)
			{
				out1.WriteShort((int)this.field_2_cell_offsets[i]);
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x0004CB5E File Offset: 0x0004AD5E
		protected override int DataSize
		{
			get
			{
				return 4 + this.field_2_cell_offsets.Length * 2;
			}
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0004CB6C File Offset: 0x0004AD6C
		public static int CalculateSizeOfRecords(int nBlocks, int nRows)
		{
			return nBlocks * 8 + nRows * 2;
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0004CB75 File Offset: 0x0004AD75
		public override short Sid
		{
			get
			{
				return 215;
			}
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0004CB7C File Offset: 0x0004AD7C
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000BB5 RID: 2997
		public const int BLOCK_SIZE = 32;

		// Token: 0x04000BB6 RID: 2998
		public const short sid = 215;

		// Token: 0x04000BB7 RID: 2999
		private int field_1_row_offset;

		// Token: 0x04000BB8 RID: 3000
		private short[] field_2_cell_offsets;
	}
}
