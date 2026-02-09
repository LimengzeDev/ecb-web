using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000030 RID: 48
	public abstract class Fixed0ArgFunction : Function0Arg, Function
	{
		// Token: 0x06000182 RID: 386 RVA: 0x00004CA0 File Offset: 0x00002EA0
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex);
		}

		// Token: 0x06000183 RID: 387
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex);
	}
}
