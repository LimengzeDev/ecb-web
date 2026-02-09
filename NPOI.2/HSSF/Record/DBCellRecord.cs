using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000331 RID: 817
	public class DBCellRecord : StandardRecord
	{
		// Token: 0x06001E48 RID: 7752 RVA: 0x0005759F File Offset: 0x0005579F
		public DBCellRecord()
		{
			this.field_2_cell_offsets = new short[0];
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000575B4 File Offset: 0x000557B4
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

		// Token: 0x06001E4A RID: 7754 RVA: 0x00057609 File Offset: 0x00055809
		public DBCellRecord(int rowOffset, short[] cellOffsets)
		{
			this.field_1_row_offset = rowOffset;
			this.field_2_cell_offsets = cellOffsets;
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x00057620 File Offset: 0x00055820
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

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x00057682 File Offset: 0x00055882
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x0005768A File Offset: 0x0005588A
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

		// Token: 0x06001E4E RID: 7758 RVA: 0x00057693 File Offset: 0x00055893
		public short GetCellOffsetAt(int index)
		{
			return this.field_2_cell_offsets[index];
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x0005769D File Offset: 0x0005589D
		public int NumCellOffsets
		{
			get
			{
				return this.field_2_cell_offsets.Length;
			}
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000576A8 File Offset: 0x000558A8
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

		// Token: 0x06001E51 RID: 7761 RVA: 0x0005774C File Offset: 0x0005594C
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_row_offset);
			for (int i = 0; i < this.field_2_cell_offsets.Length; i++)
			{
				out1.WriteShort((int)this.field_2_cell_offsets[i]);
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x00057786 File Offset: 0x00055986
		protected override int DataSize
		{
			get
			{
				return 4 + this.field_2_cell_offsets.Length * 2;
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x00057794 File Offset: 0x00055994
		public static int CalculateSizeOfRecords(int nBlocks, int nRows)
		{
			return nBlocks * 8 + nRows * 2;
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x0005779D File Offset: 0x0005599D
		public override short Sid
		{
			get
			{
				return 215;
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000577A4 File Offset: 0x000559A4
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000E9D RID: 3741
		public const short sid = 215;

		// Token: 0x04000E9E RID: 3742
		public static int BLOCK_SIZE = 32;

		// Token: 0x04000E9F RID: 3743
		private int field_1_row_offset;

		// Token: 0x04000EA0 RID: 3744
		private short[] field_2_cell_offsets;
	}
}
