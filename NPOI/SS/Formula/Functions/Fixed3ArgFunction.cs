using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000441 RID: 1089
	public abstract class Fixed3ArgFunction : Function3Arg, Function
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x00083EB9 File Offset: 0x000820B9
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 3)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2]);
		}

		// Token: 0x060028B1 RID: 10417
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2);
	}
}
