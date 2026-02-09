using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004EB RID: 1259
	public class ExpPtg : ControlPtg
	{
		// Token: 0x06002B9F RID: 11167 RVA: 0x0008CA7B File Offset: 0x0008AC7B
		public ExpPtg(ILittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadShort();
			this.field_2_first_col = in1.ReadShort();
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x0008CA9B File Offset: 0x0008AC9B
		public ExpPtg(int firstRow, int firstCol)
		{
			this.field_1_first_row = (short)firstRow;
			this.field_2_first_col = (short)firstCol;
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x0008CAB3 File Offset: 0x0008ACB3
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(1 + base.PtgClass));
			out1.WriteShort((int)this.field_1_first_row);
			out1.WriteShort((int)this.field_2_first_col);
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x0008CADB File Offset: 0x0008ACDB
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x0008CADE File Offset: 0x0008ACDE
		public short Row
		{
			get
			{
				return this.field_1_first_row;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x0008CAE6 File Offset: 0x0008ACE6
		public short Column
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x0008CAEE File Offset: 0x0008ACEE
		public override string ToFormulaString()
		{
			throw new RecordFormatException("Coding Error: Expected ExpPtg to be Converted from Shared to Non-Shared Formula by ValueRecordsAggregate, but it wasn't");
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x0008CAFC File Offset: 0x0008ACFC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[Array Formula or Shared Formula]\n");
			stringBuilder.Append("row = ").Append(this.Row).Append("\n");
			stringBuilder.Append("col = ").Append(this.Column).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0400145D RID: 5213
		private const int SIZE = 5;

		// Token: 0x0400145E RID: 5214
		public const byte sid = 1;

		// Token: 0x0400145F RID: 5215
		private short field_1_first_row;

		// Token: 0x04001460 RID: 5216
		private short field_2_first_col;
	}
}
