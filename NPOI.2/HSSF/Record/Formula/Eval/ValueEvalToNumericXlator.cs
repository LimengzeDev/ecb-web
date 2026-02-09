using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020000CB RID: 203
	public class ValueEvalToNumericXlator
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x0000F1E7 File Offset: 0x0000D3E7
		public ValueEvalToNumericXlator(int flags)
		{
			this.flags = flags;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		public ValueEval AttemptXlateToNumeric(ValueEval eval)
		{
			ValueEval result;
			if (eval == null)
			{
				result = BlankEval.instance;
			}
			else if (eval is NumberEval)
			{
				result = eval;
			}
			else if (eval is BoolEval)
			{
				result = (((this.flags & ValueEvalToNumericXlator.BOOL_IS_PARSED) > 0) ? ((NumericValueEval)eval) : this.XlateBlankEval(ValueEvalToNumericXlator.BLANK_IS_PARSED));
			}
			else if (eval is StringEval)
			{
				result = this.XlateStringEval((StringEval)eval);
			}
			else if (eval is RefEval)
			{
				result = this.XlateRefEval((RefEval)eval);
			}
			else if (eval is ErrorEval)
			{
				result = eval;
			}
			else
			{
				if (!(eval is BlankEval))
				{
					throw new Exception("Invalid ValueEval type passed for conversion: " + eval.GetType());
				}
				result = this.XlateBlankEval(ValueEvalToNumericXlator.BLANK_IS_PARSED);
			}
			return result;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		private ValueEval XlateBlankEval(int flag)
		{
			if ((this.flags & flag) <= 0)
			{
				return BlankEval.instance;
			}
			return NumberEval.ZERO;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0000F2E0 File Offset: 0x0000D4E0
		private ValueEval XlateRefEval(RefEval reval)
		{
			ValueEval innerValueEval = reval.InnerValueEval;
			if (innerValueEval is NumberEval)
			{
				return innerValueEval;
			}
			if (innerValueEval is BoolEval)
			{
				if ((this.flags & ValueEvalToNumericXlator.REF_BOOL_IS_PARSED) <= 0)
				{
					return BlankEval.instance;
				}
				return innerValueEval;
			}
			else
			{
				if (innerValueEval is StringEval)
				{
					return this.XlateRefStringEval((StringEval)innerValueEval);
				}
				if (innerValueEval is ErrorEval)
				{
					return innerValueEval;
				}
				if (innerValueEval is BlankEval)
				{
					return this.XlateBlankEval(ValueEvalToNumericXlator.REF_BLANK_IS_PARSED);
				}
				throw new Exception("Invalid ValueEval type passed for conversion: (" + innerValueEval.GetType().Name + ")");
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0000F370 File Offset: 0x0000D570
		private ValueEval XlateStringEval(StringEval eval)
		{
			if ((this.flags & ValueEvalToNumericXlator.STRING_IS_PARSED) > 0)
			{
				string stringValue = eval.StringValue;
				double num = OperandResolver.ParseDouble(stringValue);
				if (double.IsNaN(num))
				{
					return ErrorEval.VALUE_INVALID;
				}
				return new NumberEval(num);
			}
			else
			{
				if ((this.flags & ValueEvalToNumericXlator.STRING_IS_INVALID_VALUE) > 0)
				{
					return ErrorEval.VALUE_INVALID;
				}
				return this.XlateBlankEval(ValueEvalToNumericXlator.BLANK_IS_PARSED);
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
		private ValueEval XlateRefStringEval(StringEval sve)
		{
			if ((this.flags & ValueEvalToNumericXlator.REF_STRING_IS_PARSED) <= 0)
			{
				return BlankEval.instance;
			}
			string stringValue = sve.StringValue;
			double num = OperandResolver.ParseDouble(stringValue);
			if (double.IsNaN(num))
			{
				return ErrorEval.VALUE_INVALID;
			}
			return new NumberEval(num);
		}

		// Token: 0x040002E5 RID: 741
		public static int STRING_IS_PARSED = 1;

		// Token: 0x040002E6 RID: 742
		public static int BOOL_IS_PARSED = 2;

		// Token: 0x040002E7 RID: 743
		public static int BLANK_IS_PARSED = 4;

		// Token: 0x040002E8 RID: 744
		public static int REF_STRING_IS_PARSED = 8;

		// Token: 0x040002E9 RID: 745
		public static int REF_BOOL_IS_PARSED = 16;

		// Token: 0x040002EA RID: 746
		public static int REF_BLANK_IS_PARSED = 32;

		// Token: 0x040002EB RID: 747
		public static int STRING_IS_INVALID_VALUE = 2048;

		// Token: 0x040002EC RID: 748
		private int flags;
	}
}
