using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E4 RID: 1252
	public class BoolPtg : ScalarConstantPtg
	{
		// Token: 0x06002B74 RID: 11124 RVA: 0x0008C683 File Offset: 0x0008A883
		public BoolPtg(ILittleEndianInput in1)
		{
			this.field_1_value = (in1.ReadByte() == 1);
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x0008C69A File Offset: 0x0008A89A
		public BoolPtg(string formulaToken)
		{
			this.field_1_value = formulaToken.Equals("TRUE");
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06002B76 RID: 11126 RVA: 0x0008C6B3 File Offset: 0x0008A8B3
		public bool Value
		{
			get
			{
				return this.field_1_value;
			}
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x0008C6BB File Offset: 0x0008A8BB
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(29 + base.PtgClass));
			out1.WriteByte(this.field_1_value ? 1 : 0);
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06002B78 RID: 11128 RVA: 0x0008C6DE File Offset: 0x0008A8DE
		public override int Size
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x0008C6E1 File Offset: 0x0008A8E1
		public override string ToFormulaString()
		{
			if (!this.field_1_value)
			{
				return "FALSE";
			}
			return "TRUE";
		}

		// Token: 0x04001442 RID: 5186
		public const int SIZE = 2;

		// Token: 0x04001443 RID: 5187
		public const byte sid = 29;

		// Token: 0x04001444 RID: 5188
		private bool field_1_value;
	}
}
