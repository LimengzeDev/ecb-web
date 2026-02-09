using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200032B RID: 811
	public class PercentPtg : ValueOperatorPtg
	{
		// Token: 0x06001E1A RID: 7706 RVA: 0x00056D1D File Offset: 0x00054F1D
		private PercentPtg()
		{
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00056D25 File Offset: 0x00054F25
		protected override byte Sid
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x00056D29 File Offset: 0x00054F29
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x00056D2C File Offset: 0x00054F2C
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(PercentPtg.PERCENT);
			return stringBuilder.ToString();
		}

		// Token: 0x04000E7F RID: 3711
		public const byte sid = 20;

		// Token: 0x04000E80 RID: 3712
		public static int SIZE = 1;

		// Token: 0x04000E81 RID: 3713
		private static string PERCENT = "%";

		// Token: 0x04000E82 RID: 3714
		public static ValueOperatorPtg instance = new PercentPtg();
	}
}
