using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E9 RID: 1257
	public class EqualPtg : ValueOperatorPtg
	{
		// Token: 0x06002B92 RID: 11154 RVA: 0x0008C8C9 File Offset: 0x0008AAC9
		private EqualPtg()
		{
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x0008C8D1 File Offset: 0x0008AAD1
		protected override byte Sid
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06002B94 RID: 11156 RVA: 0x0008C8D5 File Offset: 0x0008AAD5
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x0008C8D8 File Offset: 0x0008AAD8
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001451 RID: 5201
		public const byte sid = 11;

		// Token: 0x04001452 RID: 5202
		public static ValueOperatorPtg instance = new EqualPtg();
	}
}
