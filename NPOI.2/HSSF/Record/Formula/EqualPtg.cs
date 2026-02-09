using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020003F6 RID: 1014
	public class EqualPtg : ValueOperatorPtg
	{
		// Token: 0x0600246F RID: 9327 RVA: 0x0006D4BE File Offset: 0x0006B6BE
		private EqualPtg()
		{
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x0006D4C6 File Offset: 0x0006B6C6
		protected override byte Sid
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x0006D4CA File Offset: 0x0006B6CA
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x0006D4D0 File Offset: 0x0006B6D0
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("=");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400114C RID: 4428
		public const byte sid = 11;

		// Token: 0x0400114D RID: 4429
		public static ValueOperatorPtg instance = new EqualPtg();
	}
}
