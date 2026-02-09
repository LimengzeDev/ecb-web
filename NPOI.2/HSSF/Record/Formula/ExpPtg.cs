using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002C8 RID: 712
	public class ExpPtg : ControlPtg
	{
		// Token: 0x060019E3 RID: 6627 RVA: 0x00048BAF File Offset: 0x00046DAF
		public ExpPtg(LittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadShort();
			this.field_2_first_col = in1.ReadShort();
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x00048BCF File Offset: 0x00046DCF
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(1 + base.PtgClass));
			out1.WriteShort((int)this.field_1_first_row);
			out1.WriteShort((int)this.field_2_first_col);
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x00048BF7 File Offset: 0x00046DF7
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 1;
			LittleEndian.PutShort(array, offset + 1, this.field_1_first_row);
			LittleEndian.PutShort(array, offset + 3, this.field_2_first_col);
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x00048C1B File Offset: 0x00046E1B
		public override int Size
		{
			get
			{
				return ExpPtg.SIZE;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x00048C22 File Offset: 0x00046E22
		public short Row
		{
			get
			{
				return this.field_1_first_row;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060019E8 RID: 6632 RVA: 0x00048C2A File Offset: 0x00046E2A
		public short Column
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x00048C32 File Offset: 0x00046E32
		public override string ToFormulaString()
		{
			throw new RecordFormatException("Coding Error: Expected ExpPtg to be Converted from Shared to Non-Shared Formula by ValueRecordsAggregate, but it wasn't");
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00048C40 File Offset: 0x00046E40
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[Array Formula or Shared Formula]\n");
			stringBuilder.Append("row = ").Append(this.Row).Append("\n");
			stringBuilder.Append("col = ").Append(this.Column).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000C3C RID: 3132
		public const byte sid = 1;

		// Token: 0x04000C3D RID: 3133
		private static int SIZE = 5;

		// Token: 0x04000C3E RID: 3134
		private short field_1_first_row;

		// Token: 0x04000C3F RID: 3135
		private short field_2_first_col;
	}
}
