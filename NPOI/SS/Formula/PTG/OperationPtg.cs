using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D3 RID: 1235
	[Serializable]
	public abstract class OperationPtg : Ptg
	{
		// Token: 0x06002AF3 RID: 10995
		public abstract string ToFormulaString(string[] operands);

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06002AF4 RID: 10996
		public abstract int NumberOfOperands { get; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x0008B454 File Offset: 0x00089654
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x04001405 RID: 5125
		public const int TYPE_UNARY = 0;

		// Token: 0x04001406 RID: 5126
		public const int TYPE_BINARY = 1;

		// Token: 0x04001407 RID: 5127
		public const int TYPE_FUNCTION = 2;
	}
}
