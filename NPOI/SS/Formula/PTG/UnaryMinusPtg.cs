using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050C RID: 1292
	public class UnaryMinusPtg : ValueOperatorPtg
	{
		// Token: 0x06002C74 RID: 11380 RVA: 0x0008E38C File Offset: 0x0008C58C
		private UnaryMinusPtg()
		{
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x0008E394 File Offset: 0x0008C594
		protected override byte Sid
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x0008E398 File Offset: 0x0008C598
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x0008E39C File Offset: 0x0008C59C
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("-");
			stringBuilder.Append(operands[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x040014C3 RID: 5315
		public const byte sid = 19;

		// Token: 0x040014C4 RID: 5316
		private const string MINUS = "-";

		// Token: 0x040014C5 RID: 5317
		public static readonly ValueOperatorPtg instance = new UnaryMinusPtg();
	}
}
