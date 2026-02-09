using System;
using System.Text;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050B RID: 1291
	public class TblPtg : ControlPtg
	{
		// Token: 0x06002C6D RID: 11373 RVA: 0x0008E2C5 File Offset: 0x0008C4C5
		public TblPtg(ILittleEndianInput in1)
		{
			this.field_1_first_row = in1.ReadUShort();
			this.field_2_first_col = in1.ReadUShort();
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x0008E2E5 File Offset: 0x0008C4E5
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(2 + base.PtgClass));
			out1.WriteShort(this.field_1_first_row);
			out1.WriteShort(this.field_2_first_col);
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x0008E30D File Offset: 0x0008C50D
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002C70 RID: 11376 RVA: 0x0008E310 File Offset: 0x0008C510
		public int Row
		{
			get
			{
				return this.field_1_first_row;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x0008E318 File Offset: 0x0008C518
		public int Column
		{
			get
			{
				return this.field_2_first_col;
			}
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0008E320 File Offset: 0x0008C520
		public override string ToFormulaString()
		{
			throw new RecordFormatException("Table and Arrays are not yet supported");
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0008E32C File Offset: 0x0008C52C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("[Data Table - Parent cell is an interior cell in a data table]\n");
			stringBuilder.Append("top left row = ").Append(this.Row).Append("\n");
			stringBuilder.Append("top left col = ").Append(this.Column).Append("\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040014BF RID: 5311
		private const int SIZE = 5;

		// Token: 0x040014C0 RID: 5312
		public const byte sid = 2;

		// Token: 0x040014C1 RID: 5313
		private int field_1_first_row;

		// Token: 0x040014C2 RID: 5314
		private int field_2_first_col;
	}
}
