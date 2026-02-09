using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002F9 RID: 761
	public class NotEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06001C3A RID: 7226 RVA: 0x00050588 File Offset: 0x0004E788
		private NotEqualPtg()
		{
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001C3B RID: 7227 RVA: 0x00050590 File Offset: 0x0004E790
		protected override byte Sid
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x00050594 File Offset: 0x0004E794
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x00050598 File Offset: 0x0004E798
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("<>");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000D62 RID: 3426
		public const byte sid = 14;

		// Token: 0x04000D63 RID: 3427
		public static ValueOperatorPtg instance = new NotEqualPtg();
	}
}
