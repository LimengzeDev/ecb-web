using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000087 RID: 135
	public class Lookup : Function
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x00009D08 File Offset: 0x00007F08
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			switch (args.Length)
			{
			case 2:
				throw new Exception("Two arg version of LOOKUP not supported yet");
			case 3:
			{
				ValueEval result;
				try
				{
					ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcCellRow, srcCellCol);
					AreaEval ae = LookupUtils.ResolveTableArrayArg(args[1]);
					AreaEval ae2 = LookupUtils.ResolveTableArrayArg(args[2]);
					ValueVector valueVector = Lookup.CreateVector(ae);
					ValueVector valueVector2 = Lookup.CreateVector(ae2);
					if (valueVector.Size > valueVector2.Size)
					{
						throw new Exception("Lookup vector and result vector of differing sizes not supported yet");
					}
					int index = LookupUtils.LookupIndexOfValue(singleValue, valueVector, true);
					result = valueVector2.GetItem(index);
				}
				catch (EvaluationException ex)
				{
					result = ex.GetErrorEval();
				}
				return result;
			}
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00009DBC File Offset: 0x00007FBC
		private static ValueVector CreateVector(AreaEval ae)
		{
			ValueVector valueVector = LookupUtils.CreateVector(ae);
			if (valueVector != null)
			{
				return valueVector;
			}
			throw new InvalidOperationException("non-vector lookup or result areas not supported yet");
		}
	}
}
