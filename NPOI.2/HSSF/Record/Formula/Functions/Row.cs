using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200025D RID: 605
	public class Row : Function0Arg, Function1Arg, Function
	{
		// Token: 0x06001633 RID: 5683 RVA: 0x0003C43A File Offset: 0x0003A63A
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval((double)(srcRowIndex + 1));
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x0003C448 File Offset: 0x0003A648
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

		// Token: 0x06001635 RID: 5685 RVA: 0x0003C490 File Offset: 0x0003A690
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
