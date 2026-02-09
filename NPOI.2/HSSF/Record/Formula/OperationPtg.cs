using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public abstract class OperationPtg : Ptg
	{
		// Token: 0x06000139 RID: 313
		public abstract string ToFormulaString(string[] operands);

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600013A RID: 314
		public abstract int NumberOfOperands { get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000045E4 File Offset: 0x000027E4
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x040000BB RID: 187
		public static int TYPE_UNARY = 0;

		// Token: 0x040000BC RID: 188
		public static int TYPE_BINARY = 1;

		// Token: 0x040000BD RID: 189
		public static int TYPE_FUNCTION = 2;
	}
}
