using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000369 RID: 873
	public class AddPtg : ValueOperatorPtg
	{
		// Token: 0x0600204F RID: 8271 RVA: 0x0005DC8C File Offset: 0x0005BE8C
		private AddPtg()
		{
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x0005DC94 File Offset: 0x0005BE94
		protected override byte Sid
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x0005DC97 File Offset: 0x0005BE97
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x0005DC9C File Offset: 0x0005BE9C
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(AddPtg.Add);
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000F88 RID: 3976
		public const byte sid = 3;

		// Token: 0x04000F89 RID: 3977
		private static string Add = "+";

		// Token: 0x04000F8A RID: 3978
		public static ValueOperatorPtg instance = new AddPtg();
	}
}
