using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004C1 RID: 1217
	public class Vlookup : Var3or4ArgFunction
	{
		// Token: 0x06002A6A RID: 10858 RVA: 0x00089533 File Offset: 0x00087733
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, Vlookup.DEFAULT_ARG3);
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x00089548 File Offset: 0x00087748
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval lookup_value, ValueEval table_array, ValueEval col_index, ValueEval range_lookup)
		{
			ValueEval result;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(lookup_value, srcRowIndex, srcColumnIndex);
				TwoDEval tableArray = LookupUtils.ResolveTableArrayArg(table_array);
				bool isRangeLookup = LookupUtils.ResolveRangeLookupArg(range_lookup, srcRowIndex, srcColumnIndex);
				int index = LookupUtils.LookupIndexOfValue(singleValue, LookupUtils.CreateColumnVector(tableArray, 0), isRangeLookup);
				int colIndex = LookupUtils.ResolveRowOrColIndexArg(col_index, srcRowIndex, srcColumnIndex);
				ValueVector valueVector = this.CreateResultColumnVector(tableArray, colIndex);
				result = valueVector.GetItem(index);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000895C0 File Offset: 0x000877C0
		private ValueVector CreateResultColumnVector(TwoDEval tableArray, int colIndex)
		{
			if (colIndex >= tableArray.Width)
			{
				throw EvaluationException.InvalidRef();
			}
			return LookupUtils.CreateColumnVector(tableArray, colIndex);
		}

		// Token: 0x040013D2 RID: 5074
		private static ValueEval DEFAULT_ARG3 = BoolEval.TRUE;
	}
}
