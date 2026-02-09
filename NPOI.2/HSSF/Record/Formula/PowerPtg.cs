using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000078 RID: 120
	public class PowerPtg : ValueOperatorPtg
	{
		// Token: 0x060003C8 RID: 968 RVA: 0x0000965F File Offset: 0x0000785F
		private PowerPtg()
		{
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00009667 File Offset: 0x00007867
		protected override byte Sid
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000966A File Offset: 0x0000786A
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00009670 File Offset: 0x00007870
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("^");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040001B7 RID: 439
		public const byte sid = 7;

		// Token: 0x040001B8 RID: 440
		public static ValueOperatorPtg instance = new PowerPtg();
	}
}
