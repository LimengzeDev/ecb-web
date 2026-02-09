using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AF RID: 175
	public class IPMT : NumericFunction
	{
		// Token: 0x060003F6 RID: 1014 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
		protected override double Eval(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 4)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcCellRow, srcCellCol);
			ValueEval singleValue2 = OperandResolver.GetSingleValue(args[1], srcCellRow, srcCellCol);
			ValueEval singleValue3 = OperandResolver.GetSingleValue(args[2], srcCellRow, srcCellCol);
			ValueEval singleValue4 = OperandResolver.GetSingleValue(args[3], srcCellRow, srcCellCol);
			double r = OperandResolver.CoerceValueToDouble(singleValue);
			int per = OperandResolver.CoerceValueToInt(singleValue2);
			int nper = OperandResolver.CoerceValueToInt(singleValue3);
			double pv = OperandResolver.CoerceValueToDouble(singleValue4);
			double result = Finance.IPMT(r, per, nper, pv);
			NumericFunction.CheckValue(result);
			return result;
		}
	}
}
