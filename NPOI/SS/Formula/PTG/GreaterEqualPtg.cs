using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F1 RID: 1265
	public class GreaterEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06002BC1 RID: 11201 RVA: 0x0008D4EF File Offset: 0x0008B6EF
		private GreaterEqualPtg()
		{
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x0008D4F7 File Offset: 0x0008B6F7
		protected override byte Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x0008D4FB File Offset: 0x0008B6FB
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x0008D500 File Offset: 0x0008B700
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(">=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001471 RID: 5233
		public const int SIZE = 1;

		// Token: 0x04001472 RID: 5234
		public const byte sid = 12;

		// Token: 0x04001473 RID: 5235
		public static ValueOperatorPtg instance = new GreaterEqualPtg();
	}
}
