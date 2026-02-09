using System;
using System.Text;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000027 RID: 39
	public class LessThanPtg : ValueOperatorPtg
	{
		// Token: 0x06000159 RID: 345 RVA: 0x000047B2 File Offset: 0x000029B2
		private LessThanPtg()
		{
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000047BA File Offset: 0x000029BA
		protected override byte Sid
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000047BE File Offset: 0x000029BE
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000047C4 File Offset: 0x000029C4
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(LessThanPtg.LESSTHAN);
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x040000C6 RID: 198
		public const byte sid = 9;

		// Token: 0x040000C7 RID: 199
		private static string LESSTHAN = "<";

		// Token: 0x040000C8 RID: 200
		public static ValueOperatorPtg instance = new LessThanPtg();
	}
}
