using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000035 RID: 53
	public abstract class Fixed2ArgFunction : Function2Arg, Function
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00004CF1 File Offset: 0x00002EF1
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1]);
		}

		// Token: 0x0600018C RID: 396
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);
	}
}
