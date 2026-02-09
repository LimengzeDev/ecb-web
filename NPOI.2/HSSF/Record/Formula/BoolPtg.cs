using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002A5 RID: 677
	public class BoolPtg : ScalarConstantPtg
	{
		// Token: 0x06001831 RID: 6193 RVA: 0x00043CF7 File Offset: 0x00041EF7
		public BoolPtg(LittleEndianInput in1)
		{
			this.field_1_value = (in1.ReadByte() == 1);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x00043D0E File Offset: 0x00041F0E
		public BoolPtg(string formulaToken)
		{
			this.field_1_value = formulaToken.Equals("TRUE");
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x00043D27 File Offset: 0x00041F27
		public bool Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x00043D2F File Offset: 0x00041F2F
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(29 + base.PtgClass));
			out1.WriteByte(this.field_1_value ? 1 : 0);
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00043D52 File Offset: 0x00041F52
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 29;
			array[offset + 1] = (this.field_1_value ? 1 : 0);
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x00043D6B File Offset: 0x00041F6B
		public override int Size
		{
			get
			{
				return BoolPtg.SIZE;
			}
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00043D72 File Offset: 0x00041F72
		public override string ToFormulaString()
		{
			if (!this.field_1_value)
			{
				return "FALSE";
			}
			return "TRUE";
		}

		// Token: 0x04000B86 RID: 2950
		public const byte sid = 29;

		// Token: 0x04000B87 RID: 2951
		public static int SIZE = 2;

		// Token: 0x04000B88 RID: 2952
		private bool field_1_value;
	}
}
