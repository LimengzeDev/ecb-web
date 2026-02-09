using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200007B RID: 123
	public class GreaterThanPtg : ValueOperatorPtg
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00009752 File Offset: 0x00007952
		private GreaterThanPtg()
		{
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000975A File Offset: 0x0000795A
		protected override byte Sid
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000975E File Offset: 0x0000795E
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00009764 File Offset: 0x00007964
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(GreaterThanPtg.GREATERTHAN);
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040001BC RID: 444
		public const byte sid = 13;

		// Token: 0x040001BD RID: 445
		private static string GREATERTHAN = ">";

		// Token: 0x040001BE RID: 446
		public static ValueOperatorPtg instance = new GreaterThanPtg();
	}
}
