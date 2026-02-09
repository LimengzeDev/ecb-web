using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045F RID: 1119
	public class Lookup : Function
	{
		// Token: 0x06002918 RID: 10520 RVA: 0x000852F4 File Offset: 0x000834F4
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

		// Token: 0x06002919 RID: 10521 RVA: 0x000853A8 File Offset: 0x000835A8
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
