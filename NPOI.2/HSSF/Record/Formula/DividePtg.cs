using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200026F RID: 623
	public class DividePtg : ValueOperatorPtg
	{
		// Token: 0x0600167A RID: 5754 RVA: 0x0003CFA8 File Offset: 0x0003B1A8
		private DividePtg()
		{
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x0003CFB0 File Offset: 0x0003B1B0
		protected override byte Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x0003CFB3 File Offset: 0x0003B1B3
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0003CFB8 File Offset: 0x0003B1B8
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("/");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040009F0 RID: 2544
		public const byte sid = 6;

		// Token: 0x040009F1 RID: 2545
		public static ValueOperatorPtg instance = new DividePtg();
	}
}
