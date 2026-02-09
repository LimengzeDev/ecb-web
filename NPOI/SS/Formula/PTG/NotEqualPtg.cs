using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FE RID: 1278
	public class NotEqualPtg : ValueOperatorPtg
	{
		// Token: 0x06002C17 RID: 11287 RVA: 0x0008DAB3 File Offset: 0x0008BCB3
		private NotEqualPtg()
		{
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002C18 RID: 11288 RVA: 0x0008DABB File Offset: 0x0008BCBB
		protected override byte Sid
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06002C19 RID: 11289 RVA: 0x0008DABF File Offset: 0x0008BCBF
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x0008DAC4 File Offset: 0x0008BCC4
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("<>");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400149A RID: 5274
		public const byte sid = 14;

		// Token: 0x0400149B RID: 5275
		public static ValueOperatorPtg instance = new NotEqualPtg();
	}
}
