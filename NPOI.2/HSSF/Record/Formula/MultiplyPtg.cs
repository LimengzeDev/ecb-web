using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002C2 RID: 706
	public class MultiplyPtg : ValueOperatorPtg
	{
		// Token: 0x060019D0 RID: 6608 RVA: 0x000489BC File Offset: 0x00046BBC
		private MultiplyPtg()
		{
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x000489C4 File Offset: 0x00046BC4
		protected override byte Sid
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060019D2 RID: 6610 RVA: 0x000489C7 File Offset: 0x00046BC7
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x000489CC File Offset: 0x00046BCC
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("*");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000C38 RID: 3128
		public const byte sid = 5;

		// Token: 0x04000C39 RID: 3129
		public static ValueOperatorPtg instance = new MultiplyPtg();
	}
}
