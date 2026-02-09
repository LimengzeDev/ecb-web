using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049A RID: 1178
	public class Row : Function0Arg, Function1Arg, Function
	{
		// Token: 0x060029ED RID: 10733 RVA: 0x00087A8A File Offset: 0x00085C8A
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval((double)(srcRowIndex + 1));
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x00087A98 File Offset: 0x00085C98
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			if (arg0 is AreaEval)
			{
				num = ((AreaEval)arg0).FirstRow;
			}
			else
			{
				if (!(arg0 is RefEval))
				{
					return ErrorEval.VALUE_INVALID;
				}
				num = ((RefEval)arg0).Row;
			}
			return new NumberEval((double)(num + 1));
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x00087AE0 File Offset: 0x00085CE0
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 0:
				return new NumberEval((double)(srcRowIndex + 1));
			case 1:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}
	}
}
