using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000174 RID: 372
	public class LessEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06000DFE RID: 3582 RVA: 0x0002317B File Offset: 0x0002137B
		private LessEqualPtg()
		{
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00023183 File Offset: 0x00021383
		protected override byte Sid
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00023187 File Offset: 0x00021387
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0002318C File Offset: 0x0002138C
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("<=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000554 RID: 1364
		public const byte sid = 10;

		// Token: 0x04000555 RID: 1365
		public static ValueOperatorPtg instance = new LessEqualPtg();
	}
}
