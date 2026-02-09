using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000502 RID: 1282
	public class PowerPtg : ValueOperatorPtg
	{
		// Token: 0x06002C2E RID: 11310 RVA: 0x0008DC03 File Offset: 0x0008BE03
		private PowerPtg()
		{
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06002C2F RID: 11311 RVA: 0x0008DC0B File Offset: 0x0008BE0B
		protected override byte Sid
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x0008DC0E File Offset: 0x0008BE0E
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0008DC14 File Offset: 0x0008BE14
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("^");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040014A6 RID: 5286
		public const byte sid = 7;

		// Token: 0x040014A7 RID: 5287
		public static ValueOperatorPtg instance = new PowerPtg();
	}
}
