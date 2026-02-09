using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000170 RID: 368
	public class UnaryMinusPtg : ValueOperatorPtg
	{
		// Token: 0x06000DE2 RID: 3554 RVA: 0x00022FE5 File Offset: 0x000211E5
		private UnaryMinusPtg()
		{
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00022FED File Offset: 0x000211ED
		protected override byte Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00022FF1 File Offset: 0x000211F1
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00022FF4 File Offset: 0x000211F4
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(UnaryMinusPtg.MINUS);
			stringBuilder.Append(operands[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400054A RID: 1354
		public const byte sid = 19;

		// Token: 0x0400054B RID: 1355
		private static string MINUS = "-";

		// Token: 0x0400054C RID: 1356
		public static ValueOperatorPtg instance = new UnaryMinusPtg();
	}
}
