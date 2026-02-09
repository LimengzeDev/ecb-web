using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000300 RID: 768
	public class Index : Function2Arg, Function3Arg, Function4Arg, Function
	{
		// Token: 0x06001C4D RID: 7245 RVA: 0x000507F8 File Offset: 0x0004E9F8
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			AreaEval ae = Index.ConvertFirstArg(arg0);
			bool colArgWasPassed = false;
			int pColumnIx = 0;
			ValueEval result;
			try
			{
				int pRowIx = Index.ResolveIndexArg(arg1, srcRowIndex, srcColumnIndex);
				result = Index.GetValueFromArea(ae, pRowIx, pColumnIx, colArgWasPassed, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00050848 File Offset: 0x0004EA48
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			AreaEval ae = Index.ConvertFirstArg(arg0);
			bool colArgWasPassed = true;
			ValueEval result;
			try
			{
				int pColumnIx = Index.ResolveIndexArg(arg2, srcRowIndex, srcColumnIndex);
				int pRowIx = Index.ResolveIndexArg(arg1, srcRowIndex, srcColumnIndex);
				result = Index.GetValueFromArea(ae, pRowIx, pColumnIx, colArgWasPassed, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000508A0 File Offset: 0x0004EAA0
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			throw new Exception("Incomplete code - don't know how to support the 'area_num' parameter yet)");
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000508AC File Offset: 0x0004EAAC
		private static AreaEval ConvertFirstArg(ValueEval arg0)
		{
			if (arg0 is RefEval)
			{
				return ((RefEval)arg0).Offset(0, 0, 0, 0);
			}
			if (arg0 is AreaEval)
			{
				return (AreaEval)arg0;
			}
			throw new Exception("Incomplete code - cannot handle first arg of type (" + arg0.GetType().Name + ")");
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00050904 File Offset: 0x0004EB04
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 2:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1]);
			case 3:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2]);
			case 4:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], args[3]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00050968 File Offset: 0x0004EB68
		private static ValueEval GetValueFromArea(AreaEval ae, int pRowIx, int pColumnIx, bool colArgWasPassed, int srcRowIx, int srcColIx)
		{
			bool flag = pRowIx == 0;
			bool flag2 = pColumnIx == 0;
			int num;
			int num2;
			if (ae.IsRow)
			{
				if (ae.IsColumn)
				{
					num = (flag ? 0 : (pRowIx - 1));
					num2 = (flag2 ? 0 : (pColumnIx - 1));
				}
				else if (colArgWasPassed)
				{
					num = (flag ? 0 : (pRowIx - 1));
					num2 = pColumnIx - 1;
				}
				else
				{
					num = 0;
					num2 = pRowIx - 1;
					flag2 = flag;
				}
			}
			else if (ae.IsColumn)
			{
				if (flag)
				{
					num = srcRowIx - ae.FirstRow;
				}
				else
				{
					num = pRowIx - 1;
				}
				if (flag2)
				{
					num2 = 0;
				}
				else
				{
					num2 = (flag2 ? 0 : (pColumnIx - 1));
				}
			}
			else
			{
				if (!colArgWasPassed)
				{
					throw new EvaluationException((pRowIx < 0) ? ErrorEval.VALUE_INVALID : ErrorEval.REF_INVALID);
				}
				if (flag)
				{
					num = srcRowIx - ae.FirstRow;
				}
				else
				{
					num = pRowIx - 1;
				}
				if (flag2)
				{
					num2 = srcColIx - ae.FirstColumn;
				}
				else
				{
					num2 = pColumnIx - 1;
				}
			}
			int width = ae.Width;
			int height = ae.Height;
			if ((!flag && num >= height) || (!flag2 && num2 >= width))
			{
				throw new EvaluationException(ErrorEval.REF_INVALID);
			}
			if (num < 0 || num2 < 0 || num >= height || num2 >= width)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return ae.GetRelativeValue(num, num2);
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00050A84 File Offset: 0x0004EC84
		private static int ResolveIndexArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			if (singleValue == MissingArgEval.instance)
			{
				return 0;
			}
			if (singleValue == BlankEval.instance)
			{
				return 0;
			}
			int num = OperandResolver.CoerceValueToInt(singleValue);
			if (num < 0)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return num;
		}
	}
}
