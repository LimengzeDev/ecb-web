using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000145 RID: 325
	public abstract class RelationalOperationEval : Fixed2ArgFunction
	{
		// Token: 0x06000B8D RID: 2957 RVA: 0x0001BE68 File Offset: 0x0001A068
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
						return string.Compare(stringEval.StringValue, stringEval2.StringValue, true);
					}
					return 1;
				}
				else
				{
					if (vb is StringEval)
					{
						return -1;
					}
					if (va is NumberEval && vb is NumberEval)
					{
						NumberEval numberEval = (NumberEval)va;
						NumberEval numberEval2 = (NumberEval)vb;
						return numberEval.NumberValue.CompareTo(numberEval2.NumberValue);
					}
					throw new ArgumentException(string.Concat(new string[]
					{
						"Bad operand types (",
						va.GetType().Name,
						"), (",
						vb.GetType().Name,
						")"
					}));
				}
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0001BF9C File Offset: 0x0001A19C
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
					return numberEval.NumberValue.CompareTo(0.0);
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

		// Token: 0x06000B8F RID: 2959 RVA: 0x0001C038 File Offset: 0x0001A238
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

		// Token: 0x06000B90 RID: 2960
		public abstract bool ConvertComparisonResult(int cmpResult);

		// Token: 0x04000453 RID: 1107
		public static Function EqualEval = new EqualEval();

		// Token: 0x04000454 RID: 1108
		public static Function NotEqualEval = new NotEqualEval();

		// Token: 0x04000455 RID: 1109
		public static Function LessEqualEval = new LessEqualEval();

		// Token: 0x04000456 RID: 1110
		public static Function LessThanEval = new LessThanEval();

		// Token: 0x04000457 RID: 1111
		public static Function GreaterEqualEval = new GreaterEqualEval();

		// Token: 0x04000458 RID: 1112
		public static Function GreaterThanEval = new GreaterThanEval();
	}
}
