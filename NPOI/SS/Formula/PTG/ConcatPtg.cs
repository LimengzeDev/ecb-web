using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E5 RID: 1253
	public class ConcatPtg : ValueOperatorPtg
	{
		// Token: 0x06002B7A RID: 11130 RVA: 0x0008C6F6 File Offset: 0x0008A8F6
		private ConcatPtg()
		{
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x0008C6FE File Offset: 0x0008A8FE
		protected override byte Sid
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x0008C701 File Offset: 0x0008A901
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x0008C704 File Offset: 0x0008A904
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("&");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001445 RID: 5189
		public const byte sid = 8;

		// Token: 0x04001446 RID: 5190
		private const string CONCAT = "&";

		// Token: 0x04001447 RID: 5191
		public static readonly ValueOperatorPtg instance = new ConcatPtg();
	}
}
