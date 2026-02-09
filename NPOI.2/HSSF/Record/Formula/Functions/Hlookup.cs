using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000088 RID: 136
	public class Hlookup : Function
	{
		// Token: 0x06000407 RID: 1031 RVA: 0x00009DE8 File Offset: 0x00007FE8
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

		// Token: 0x06000408 RID: 1032 RVA: 0x00009E8C File Offset: 0x0000808C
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
