using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FB RID: 1275
	public class MultiplyPtg : ValueOperatorPtg
	{
		// Token: 0x06002C00 RID: 11264 RVA: 0x0008D937 File Offset: 0x0008BB37
		private MultiplyPtg()
		{
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x0008D93F File Offset: 0x0008BB3F
		protected override byte Sid
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x0008D942 File Offset: 0x0008BB42
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x0008D948 File Offset: 0x0008BB48
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("*");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400148F RID: 5263
		public const byte sid = 5;

		// Token: 0x04001490 RID: 5264
		public static ValueOperatorPtg instance = new MultiplyPtg();
	}
}
