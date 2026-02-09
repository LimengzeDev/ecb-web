using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003F3 RID: 1011
	public abstract class Fixed4ArgFunction : Function4Arg, Function
	{
		// Token: 0x06002460 RID: 9312 RVA: 0x0006CF1F File Offset: 0x0006B11F
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 4)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], args[3]);
		}

		// Token: 0x06002461 RID: 9313
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3);
	}
}
