using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004AE RID: 1198
	public class T : Fixed1ArgFunction
	{
		// Token: 0x06002A38 RID: 10808 RVA: 0x000889C4 File Offset: 0x00086BC4
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			ValueEval valueEval = arg0;
			if (valueEval is RefEval)
			{
				RefEval refEval = (RefEval)valueEval;
				valueEval = refEval.GetInnerValueEval(refEval.FirstSheetIndex);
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
