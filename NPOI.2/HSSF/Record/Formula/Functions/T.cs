using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000176 RID: 374
	public class T : Fixed1ArgFunction
	{
		// Token: 0x06000E05 RID: 3589 RVA: 0x00023248 File Offset: 0x00021448
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			ValueEval valueEval = arg0;
			if (valueEval is RefEval)
			{
				valueEval = ((RefEval)valueEval).InnerValueEval;
			}
			else if (valueEval is AreaEval)
			{
				valueEval = ((AreaEval)valueEval).GetRelativeValue(0, 0);
			}
			if (valueEval is StringEval)
			{
				return valueEval;
			}
			if (valueEval is ErrorEval)
			{
				return valueEval;
			}
			return StringEval.EMPTY_INSTANCE;
		}
	}
}
