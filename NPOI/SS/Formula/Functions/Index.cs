using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000452 RID: 1106
	public class Index : Function2Arg, Function3Arg, Function4Arg, Function
	{
		// Token: 0x060028EE RID: 10478 RVA: 0x000849E0 File Offset: 0x00082BE0
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			TwoDEval twoDEval = Index.ConvertFirstArg(arg0);
			int pColumnIx = 0;
			ValueEval result;
			try
			{
				int num = Index.ResolveIndexArg(arg1, srcRowIndex, srcColumnIndex);
				if (!twoDEval.IsColumn)
				{
					if (!twoDEval.IsRow)
					{
						return ErrorEval.REF_INVALID;
					}
					pColumnIx = num;
					num = 0;
				}
				result = Index.GetValueFromArea(twoDEval, num, pColumnIx);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x00084A48 File Offset: 0x00082C48
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			TwoDEval ae = Index.ConvertFirstArg(arg0);
			ValueEval result;
			try
			{
				int pColumnIx = Index.ResolveIndexArg(arg2, srcRowIndex, srcColumnIndex);
				int pRowIx = Index.ResolveIndexArg(arg1, srcRowIndex, srcColumnIndex);
				result = Index.GetValueFromArea(ae, pRowIx, pColumnIx);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x00084A9C File Offset: 0x00082C9C
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			throw new Exception("Incomplete code - don't know how to support the 'area_num' parameter yet)");
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x00084AA8 File Offset: 0x00082CA8
		private static TwoDEval ConvertFirstArg(ValueEval arg0)
		{
			if (arg0 is RefEval)
			{
				return ((RefEval)arg0).Offset(0, 0, 0, 0);
			}
			if (arg0 is TwoDEval)
			{
				return (TwoDEval)arg0;
			}
			throw new Exception("Incomplete code - cannot handle first arg of type (" + arg0.GetType().Name + ")");
		}

		// Token: 0x060028F2 RID: 10482 RVA: 0x00084B00 File Offset: 0x00082D00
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

		// Token: 0x060028F3 RID: 10483 RVA: 0x00084B64 File Offset: 0x00082D64
		private static ValueEval GetValueFromArea(TwoDEval ae, int pRowIx, int pColumnIx)
		{
			TwoDEval twoDEval = ae;
			if (pRowIx != 0)
			{
				if (pRowIx > ae.Height)
				{
					throw new EvaluationException(ErrorEval.REF_INVALID);
				}
				twoDEval = twoDEval.GetRow(pRowIx - 1);
			}
			if (pColumnIx != 0)
			{
				if (pColumnIx > ae.Width)
				{
					throw new EvaluationException(ErrorEval.REF_INVALID);
				}
				twoDEval = twoDEval.GetColumn(pColumnIx - 1);
			}
			return twoDEval;
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x00084BB8 File Offset: 0x00082DB8
		[Obsolete]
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

		// Token: 0x060028F5 RID: 10485 RVA: 0x00084CD4 File Offset: 0x00082ED4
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
