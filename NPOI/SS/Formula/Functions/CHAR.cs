using System;
using System.Globalization;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004AF RID: 1199
	public class CHAR : Fixed1ArgFunction
	{
		// Token: 0x06002A3A RID: 10810 RVA: 0x00088A28 File Offset: 0x00086C28
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			try
			{
				num = TextFunction.EvaluateIntArg(arg0, srcRowIndex, srcColumnIndex);
				if (num < 0 || num >= 256)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new StringEval(Convert.ToString((char)num, CultureInfo.CurrentCulture));
		}
	}
}
