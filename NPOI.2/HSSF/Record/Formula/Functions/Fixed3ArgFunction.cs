using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200026A RID: 618
	public abstract class Fixed3ArgFunction : Function3Arg, Function
	{
		// Token: 0x0600166B RID: 5739 RVA: 0x0003CE4D File Offset: 0x0003B04D
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 3)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2]);
		}

		// Token: 0x0600166C RID: 5740
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2);
	}
}
