using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000423 RID: 1059
	public abstract class Fixed0ArgFunction : Function0Arg, Function
	{
		// Token: 0x0600284A RID: 10314 RVA: 0x00082C8B File Offset: 0x00080E8B
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex);
		}

		// Token: 0x0600284B RID: 10315
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex);
	}
}
