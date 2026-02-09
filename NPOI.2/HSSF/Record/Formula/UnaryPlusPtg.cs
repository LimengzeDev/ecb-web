using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200016F RID: 367
	public class UnaryPlusPtg : ValueOperatorPtg
	{
		// Token: 0x06000DDD RID: 3549 RVA: 0x00022F90 File Offset: 0x00021190
		private UnaryPlusPtg()
		{
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00022F98 File Offset: 0x00021198
		protected override byte Sid
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00022F9C File Offset: 0x0002119C
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00022FA0 File Offset: 0x000211A0
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(UnaryPlusPtg.Add);
			stringBuilder.Append(operands[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000547 RID: 1351
		public const byte sid = 18;

		// Token: 0x04000548 RID: 1352
		private static string Add = "+";

		// Token: 0x04000549 RID: 1353
		public static ValueOperatorPtg instance = new UnaryPlusPtg();
	}
}
