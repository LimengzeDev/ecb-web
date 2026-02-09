using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200044D RID: 1101
	public abstract class Fixed4ArgFunction : Function4Arg, Function
	{
		// Token: 0x060028DF RID: 10463 RVA: 0x000847C3 File Offset: 0x000829C3
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 4)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], args[3]);
		}

		// Token: 0x060028E0 RID: 10464
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3);
	}
}
