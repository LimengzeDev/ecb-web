using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F5 RID: 1269
	public class LessEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06002BDB RID: 11227 RVA: 0x0008D6F0 File Offset: 0x0008B8F0
		private LessEqualPtg()
		{
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002BDC RID: 11228 RVA: 0x0008D6F8 File Offset: 0x0008B8F8
		protected override byte Sid
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x0008D6FC File Offset: 0x0008B8FC
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x0008D700 File Offset: 0x0008B900
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("<=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400147E RID: 5246
		public const byte sid = 10;

		// Token: 0x0400147F RID: 5247
		public static ValueOperatorPtg instance = new LessEqualPtg();
	}
}
