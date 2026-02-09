using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E8 RID: 1256
	public class DividePtg : ValueOperatorPtg
	{
		// Token: 0x06002B8D RID: 11149 RVA: 0x0008C875 File Offset: 0x0008AA75
		private DividePtg()
		{
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x0008C87D File Offset: 0x0008AA7D
		protected override byte Sid
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x0008C880 File Offset: 0x0008AA80
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x0008C884 File Offset: 0x0008AA84
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("/");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x0400144F RID: 5199
		public const byte sid = 6;

		// Token: 0x04001450 RID: 5200
		public static ValueOperatorPtg instance = new DividePtg();
	}
}
