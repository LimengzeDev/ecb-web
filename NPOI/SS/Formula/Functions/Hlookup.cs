using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000450 RID: 1104
	public class Hlookup : Function
	{
		// Token: 0x060028E7 RID: 10471 RVA: 0x00084838 File Offset: 0x00082A38
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			ValueEval rangeLookupArg = null;
			switch (args.Length)
			{
			case 3:
				break;
			case 4:
				rangeLookupArg = args[3];
				break;
			default:
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcCellRow, srcCellCol);
				AreaEval tableArray = LookupUtils.ResolveTableArrayArg(args[1]);
				bool isRangeLookup = LookupUtils.ResolveRangeLookupArg(rangeLookupArg, srcCellRow, srcCellCol);
				int index = LookupUtils.LookupIndexOfValue(singleValue, LookupUtils.CreateRowVector(tableArray, 0), isRangeLookup);
				int rowIndex = LookupUtils.ResolveRowOrColIndexArg(args[2], srcCellRow, srcCellCol);
				ValueVector valueVector = this.CreateResultColumnVector(tableArray, rowIndex);
				result = valueVector.GetItem(index);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x000848DC File Offset: 0x00082ADC
		private ValueVector CreateResultColumnVector(AreaEval tableArray, int rowIndex)
		{
			if (rowIndex >= tableArray.Height)
			{
				throw EvaluationException.InvalidRef();
			}
			return LookupUtils.CreateRowVector(tableArray, rowIndex);
		}
	}
}
