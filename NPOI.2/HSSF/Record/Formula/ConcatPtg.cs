using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000305 RID: 773
	public class ConcatPtg : ValueOperatorPtg
	{
		// Token: 0x06001C67 RID: 7271 RVA: 0x00050CC3 File Offset: 0x0004EEC3
		private ConcatPtg()
		{
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00050CCB File Offset: 0x0004EECB
		protected override byte Sid
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001C69 RID: 7273 RVA: 0x00050CCE File Offset: 0x0004EECE
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00050CD4 File Offset: 0x0004EED4
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(ConcatPtg.CONCAT);
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04000D6E RID: 3438
		public const byte sid = 8;

		// Token: 0x04000D6F RID: 3439
		private static string CONCAT = "&";

		// Token: 0x04000D70 RID: 3440
		public static ValueOperatorPtg instance = new ConcatPtg();
	}
}
