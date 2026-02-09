using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000171 RID: 369
	public class SubtractPtg : ValueOperatorPtg
	{
		// Token: 0x06000DE7 RID: 3559 RVA: 0x00023039 File Offset: 0x00021239
		private SubtractPtg()
		{
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00023041 File Offset: 0x00021241
		protected override byte Sid
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x00023044 File Offset: 0x00021244
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x00023048 File Offset: 0x00021248
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("-");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400054D RID: 1357
		public const byte sid = 4;

		// Token: 0x0400054E RID: 1358
		public static ValueOperatorPtg instance = new SubtractPtg();
	}
}
