using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000356 RID: 854
	public class GreaterEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06001FF1 RID: 8177 RVA: 0x0005CA24 File Offset: 0x0005AC24
		private GreaterEqualPtg()
		{
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x0005CA2C File Offset: 0x0005AC2C
		protected override byte Sid
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x0005CA30 File Offset: 0x0005AC30
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x0005CA34 File Offset: 0x0005AC34
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(">=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000F78 RID: 3960
		public const byte sid = 12;

		// Token: 0x04000F79 RID: 3961
		public static int SIZE = 1;

		// Token: 0x04000F7A RID: 3962
		public static ValueOperatorPtg instance = new GreaterEqualPtg();
	}
}
