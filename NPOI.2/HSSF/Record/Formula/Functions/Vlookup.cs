using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000109 RID: 265
	public class Vlookup : Var3or4ArgFunction
	{
		// Token: 0x0600095F RID: 2399 RVA: 0x00016273 File Offset: 0x00014473
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, Vlookup.DEFAULT_ARG3);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00016288 File Offset: 0x00014488
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			ValueEval result;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				AreaEval tableArray = LookupUtils.ResolveTableArrayArg(arg1);
				bool isRangeLookup = LookupUtils.ResolveRangeLookupArg(arg3, srcRowIndex, srcColumnIndex);
				int index = LookupUtils.LookupIndexOfValue(singleValue, LookupUtils.CreateColumnVector(tableArray, 0), isRangeLookup);
				int colIndex = LookupUtils.ResolveRowOrColIndexArg(arg2, srcRowIndex, srcColumnIndex);
				ValueVector valueVector = this.CreateResultColumnVector(tableArray, colIndex);
				result = valueVector.GetItem(index);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00016300 File Offset: 0x00014500
		private ValueVector CreateResultColumnVector(AreaEval tableArray, int colIndex)
		{
			if (colIndex >= tableArray.Width)
			{
				throw EvaluationException.InvalidRef();
			}
			return LookupUtils.CreateColumnVector(tableArray, colIndex);
		}

		// Token: 0x040003D6 RID: 982
		private static ValueEval DEFAULT_ARG3 = BoolEval.TRUE;
	}
}
