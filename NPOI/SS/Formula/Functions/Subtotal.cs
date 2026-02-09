using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049E RID: 1182
	public class Subtotal : Function
	{
		// Token: 0x060029FF RID: 10751 RVA: 0x00087EB0 File Offset: 0x000860B0
		private static Function FindFunction(int functionCode)
		{
			switch (functionCode)
			{
			case 1:
				return AggregateFunction.SubtotalInstance(AggregateFunction.AVERAGE);
			case 2:
				return Count.SubtotalInstance();
			case 3:
				return Counta.SubtotalInstance();
			case 4:
				return AggregateFunction.SubtotalInstance(AggregateFunction.MAX);
			case 5:
				return AggregateFunction.SubtotalInstance(AggregateFunction.MIN);
			case 6:
				return AggregateFunction.SubtotalInstance(AggregateFunction.PRODUCT);
			case 7:
				return AggregateFunction.SubtotalInstance(AggregateFunction.STDEV);
			case 8:
				throw new NotImplementedFunctionException("STDEVP");
			case 9:
				return AggregateFunction.SubtotalInstance(AggregateFunction.SUM);
			case 10:
				throw new NotImplementedFunctionException("VAR");
			case 11:
				throw new NotImplementedFunctionException("VARP");
			default:
				if (functionCode > 100 && functionCode < 112)
				{
					throw new NotImplementedException("SUBTOTAL - with 'exclude hidden values' option");
				}
				throw EvaluationException.InvalidValue();
			}
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x00087F80 File Offset: 0x00086180
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			int num = args.Length - 1;
			if (num < 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			Function function;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcRowIndex, srcColumnIndex);
				int functionCode = OperandResolver.CoerceValueToInt(singleValue);
				function = Subtotal.FindFunction(functionCode);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			ValueEval[] array = new ValueEval[num];
			Array.Copy(args, 1, array, 0, num);
			return function.Evaluate(array, srcRowIndex, srcColumnIndex);
		}
	}
}
