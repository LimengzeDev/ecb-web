using System;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003ED RID: 1005
	public abstract class RelationalOperationEval : Fixed2ArgFunction
	{
		// Token: 0x0600276C RID: 10092 RVA: 0x0007F358 File Offset: 0x0007D558
		private static int DoCompare(ValueEval va, ValueEval vb)
		{
			if (va == BlankEval.instance)
			{
				return RelationalOperationEval.CompareBlank(vb);
			}
			if (vb == BlankEval.instance)
			{
				return -RelationalOperationEval.CompareBlank(va);
			}
			if (va is BoolEval)
			{
				if (!(vb is BoolEval))
				{
					return 1;
				}
				BoolEval boolEval = (BoolEval)va;
				BoolEval boolEval2 = (BoolEval)vb;
				if (boolEval.BooleanValue == boolEval2.BooleanValue)
				{
					return 0;
				}
				if (!boolEval.BooleanValue)
				{
					return -1;
				}
				return 1;
			}
			else
			{
				if (vb is BoolEval)
				{
					return -1;
				}
				if (va is StringEval)
				{
					if (vb is StringEval)
					{
						StringEval stringEval = (StringEval)va;
						StringEval stringEval2 = (StringEval)vb;
						return string.Compare(stringEval.StringValue, stringEval2.StringValue, StringComparison.OrdinalIgnoreCase);
					}
					return 1;
				}
				else
				{
					if (vb is StringEval)
					{
						return -1;
					}
					if (!(va is NumberEval) || !(vb is NumberEval))
					{
						throw new ArgumentException(string.Concat(new string[]
						{
							"Bad operand types (",
							va.GetType().Name,
							"), (",
							vb.GetType().Name,
							")"
						}));
					}
					NumberEval numberEval = (NumberEval)va;
					NumberEval numberEval2 = (NumberEval)vb;
					if (numberEval.NumberValue == numberEval2.NumberValue)
					{
						return 0;
					}
					return NumberComparer.Compare(numberEval.NumberValue, numberEval2.NumberValue);
				}
			}
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x0007F49C File Offset: 0x0007D69C
		private static int CompareBlank(ValueEval v)
		{
			if (v == BlankEval.instance)
			{
				return 0;
			}
			if (v is BoolEval)
			{
				BoolEval boolEval = (BoolEval)v;
				if (!boolEval.BooleanValue)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (v is NumberEval)
				{
					NumberEval numberEval = (NumberEval)v;
					return NumberComparer.Compare(0.0, numberEval.NumberValue);
				}
				if (!(v is StringEval))
				{
					throw new ArgumentException("bad value class (" + v.GetType().Name + ")");
				}
				StringEval stringEval = (StringEval)v;
				if (stringEval.StringValue.Length >= 1)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0007F534 File Offset: 0x0007D734
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			ValueEval singleValue;
			ValueEval singleValue2;
			try
			{
				singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				singleValue2 = OperandResolver.GetSingleValue(arg1, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			int cmpResult = RelationalOperationEval.DoCompare(singleValue, singleValue2);
			bool b = this.ConvertComparisonResult(cmpResult);
			return BoolEval.ValueOf(b);
		}

		// Token: 0x0600276F RID: 10095
		public abstract bool ConvertComparisonResult(int cmpResult);

		// Token: 0x04001304 RID: 4868
		public static Function EqualEval = new EqualEval();

		// Token: 0x04001305 RID: 4869
		public static Function NotEqualEval = new NotEqualEval();

		// Token: 0x04001306 RID: 4870
		public static Function LessEqualEval = new LessEqualEval();

		// Token: 0x04001307 RID: 4871
		public static Function LessThanEval = new LessThanEval();

		// Token: 0x04001308 RID: 4872
		public static Function GreaterEqualEval = new GreaterEqualEval();

		// Token: 0x04001309 RID: 4873
		public static Function GreaterThanEval = new GreaterThanEval();
	}
}
