using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000251 RID: 593
	public class TblPtg : ControlPtg
	{
		// Token: 0x06001600 RID: 5632 RVA: 0x0003BD13 File Offset: 0x00039F13
		public TblPtg(LittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_first_col = in1.ReadUShort();
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0003BD33 File Offset: 0x00039F33
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(2 + base.PtgClass));
			out1.WriteShort(this.field_1_first_row);
			out1.WriteShort(this.field_2_first_col);
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x0003BD5B File Offset: 0x00039F5B
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, 2);
			LittleEndian.PutUShort(array, offset + 1, this.field_1_first_row);
			LittleEndian.PutUShort(array, offset + 3, this.field_2_first_col);
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x0003BD83 File Offset: 0x00039F83
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x0003BD86 File Offset: 0x00039F86
		public int Row
		{
			get
			{
				return this.field_1_first_row;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x0003BD8E File Offset: 0x00039F8E
		public int Column
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x0003BD96 File Offset: 0x00039F96
		public override string ToFormulaString()
		{
			throw new RecordFormatException("Table and Arrays are not yet supported");
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0003BDA4 File Offset: 0x00039FA4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[Data Table - Parent cell is an interior cell in a data table]\n");
			stringBuilder.Append("top left row = ").Append(this.Row).Append("\n");
			stringBuilder.Append("top left col = ").Append(this.Column).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040009C9 RID: 2505
		private const int SIZE = 5;

		// Token: 0x040009CA RID: 2506
		public const byte sid = 2;

		// Token: 0x040009CB RID: 2507
		private int field_1_first_row;

		// Token: 0x040009CC RID: 2508
		private int field_2_first_col;
	}
}
