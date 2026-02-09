using System;
using System.Text;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F6 RID: 1270
	public class LessThanPtg : ValueOperatorPtg
	{
		// Token: 0x06002BE0 RID: 11232 RVA: 0x0008D745 File Offset: 0x0008B945
		private LessThanPtg()
		{
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x0008D74D File Offset: 0x0008B94D
		protected override byte Sid
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x0008D751 File Offset: 0x0008B951
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x0008D754 File Offset: 0x0008B954
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append("<");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x04001480 RID: 5248
		public const byte sid = 9;

		// Token: 0x04001481 RID: 5249
		private const string LESSTHAN = "<";

		// Token: 0x04001482 RID: 5250
		public static readonly ValueOperatorPtg instance = new LessThanPtg();
	}
}
