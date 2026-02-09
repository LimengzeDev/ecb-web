using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002C RID: 44
	public abstract class Fixed1ArgFunction : Function1Arg, Function
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00004BED File Offset: 0x00002DED
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0]);
		}

		// Token: 0x06000179 RID: 377
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);
	}
}
