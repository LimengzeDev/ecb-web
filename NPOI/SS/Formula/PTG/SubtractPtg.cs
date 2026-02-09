using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050A RID: 1290
	public class SubtractPtg : ValueOperatorPtg
	{
		// Token: 0x06002C68 RID: 11368 RVA: 0x0008E271 File Offset: 0x0008C471
		private SubtractPtg()
		{
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x0008E279 File Offset: 0x0008C479
		protected override byte Sid
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002C6A RID: 11370 RVA: 0x0008E27C File Offset: 0x0008C47C
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x0008E280 File Offset: 0x0008C480
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("-");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040014BD RID: 5309
		public const byte sid = 4;

		// Token: 0x040014BE RID: 5310
		public static ValueOperatorPtg instance = new SubtractPtg();
	}
}
