using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050D RID: 1293
	public class UnaryPlusPtg : ValueOperatorPtg
	{
		// Token: 0x06002C79 RID: 11385 RVA: 0x0008E3D7 File Offset: 0x0008C5D7
		private UnaryPlusPtg()
		{
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x0008E3DF File Offset: 0x0008C5DF
		protected override byte Sid
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x0008E3E3 File Offset: 0x0008C5E3
		public override int NumberOfOperands
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x0008E3E8 File Offset: 0x0008C5E8
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(UnaryPlusPtg.Add);
			stringBuilder.Append(operands[0]);
			return stringBuilder.ToString();
		}

		// Token: 0x040014C6 RID: 5318
		public const byte sid = 18;

		// Token: 0x040014C7 RID: 5319
		private static string Add = "+";

		// Token: 0x040014C8 RID: 5320
		public static ValueOperatorPtg instance = new UnaryPlusPtg();
	}
}
