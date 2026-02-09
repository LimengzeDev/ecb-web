using System;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200021A RID: 538
	public class Countif : Function
	{
		// Token: 0x06001331 RID: 4913 RVA: 0x00031EE0 File Offset: 0x000300E0
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			int num = args.Length;
			if (num != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval rangeArg = args[0];
			ValueEval valueEval = args[1];
			if (valueEval is RefEval)
			{
				RefEval refEval = (RefEval)valueEval;
				valueEval = refEval.InnerValueEval;
			}
			if (valueEval is BlankEval)
			{
				return NumberEval.ZERO;
			}
			I_MatchPredicate criteriaPredicate = Countif.CreateCriteriaPredicate(valueEval);
			return this.CountMatchingCellsInArea(rangeArg, criteriaPredicate);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x00031F38 File Offset: 0x00030138
		private ValueEval CountMatchingCellsInArea(ValueEval rangeArg, I_MatchPredicate criteriaPredicate)
		{
			int num;
			if (rangeArg is RefEval)
			{
				num = CountUtils.CountMatchingCell((RefEval)rangeArg, criteriaPredicate);
			}
			else
			{
				if (!(rangeArg is AreaEval))
				{
					throw new ArgumentException("Bad range arg type (" + rangeArg.GetType().Name + ")");
				}
				num = CountUtils.CountMatchingCellsInArea((AreaEval)rangeArg, criteriaPredicate);
			}
			return new NumberEval((double)num);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00031F9C File Offset: 0x0003019C
		public static I_MatchPredicate CreateCriteriaPredicate(ValueEval evaluatedCriteriaArg)
		{
			if (evaluatedCriteriaArg is NumberEval)
			{
				return new Countif.NumberMatcher(((NumberEval)evaluatedCriteriaArg).NumberValue, Countif.CmpOp.OP_NONE);
			}
			if (evaluatedCriteriaArg is BoolEval)
			{
				return new Countif.BooleanMatcher(((BoolEval)evaluatedCriteriaArg).BooleanValue, Countif.CmpOp.OP_NONE);
			}
			if (evaluatedCriteriaArg is StringEval)
			{
				return Countif.CreateGeneralMatchPredicate((StringEval)evaluatedCriteriaArg);
			}
			if (evaluatedCriteriaArg == BlankEval.instance)
			{
				return null;
			}
			throw new Exception("Unexpected type for criteria (" + evaluatedCriteriaArg.GetType().Name + ")");
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00032024 File Offset: 0x00030224
		private static I_MatchPredicate CreateGeneralMatchPredicate(StringEval stringEval)
		{
			string text = stringEval.StringValue;
			Countif.CmpOp @operator = Countif.CmpOp.GetOperator(text);
			text = text.Substring(@operator.Length);
			bool? flag = Countif.ParseBoolean(text);
			if (flag != null)
			{
				return new Countif.BooleanMatcher(flag == true, @operator);
			}
			double num = OperandResolver.ParseDouble(text);
			if (!double.IsNaN(num))
			{
				return new Countif.NumberMatcher(num, @operator);
			}
			return new Countif.StringMatcher(text, @operator);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000320A0 File Offset: 0x000302A0
		public static bool? ParseBoolean(string strRep)
		{
			if (strRep.Length < 1)
			{
				return null;
			}
			char c = strRep[0];
			if (c <= 'T')
			{
				if (c == 'F')
				{
					goto IL_4B;
				}
				if (c != 'T')
				{
					goto IL_60;
				}
			}
			else
			{
				if (c == 'f')
				{
					goto IL_4B;
				}
				if (c != 't')
				{
					goto IL_60;
				}
			}
			if ("TRUE".Equals(strRep, StringComparison.InvariantCultureIgnoreCase))
			{
				return new bool?(true);
			}
			goto IL_60;
			IL_4B:
			if ("FALSE".Equals(strRep, StringComparison.InvariantCultureIgnoreCase))
			{
				return new bool?(false);
			}
			IL_60:
			return null;
		}

		// Token: 0x0200021B RID: 539
		private class CmpOp
		{
			// Token: 0x06001337 RID: 4919 RVA: 0x0003211E File Offset: 0x0003031E
			private static Countif.CmpOp op(string rep, int code)
			{
				return new Countif.CmpOp(rep, code);
			}

			// Token: 0x06001338 RID: 4920 RVA: 0x00032127 File Offset: 0x00030327
			private CmpOp(string representation, int code)
			{
				this._representation = representation;
				this._code = code;
			}

			// Token: 0x17000581 RID: 1409
			// (get) Token: 0x06001339 RID: 4921 RVA: 0x0003213D File Offset: 0x0003033D
			public int Length
			{
				get
				{
					return this._representation.Length;
				}
			}

			// Token: 0x17000582 RID: 1410
			// (get) Token: 0x0600133A RID: 4922 RVA: 0x0003214A File Offset: 0x0003034A
			public int Code
			{
				get
				{
					return this._code;
				}
			}

			// Token: 0x0600133B RID: 4923 RVA: 0x00032154 File Offset: 0x00030354
			public static Countif.CmpOp GetOperator(string value)
			{
				int length = value.Length;
				if (length < 1)
				{
					return Countif.CmpOp.OP_NONE;
				}
				switch (value[0])
				{
				case '<':
					if (length > 1)
					{
						switch (value[1])
						{
						case '=':
							return Countif.CmpOp.OP_LE;
						case '>':
							return Countif.CmpOp.OP_NE;
						}
					}
					return Countif.CmpOp.OP_LT;
				case '=':
					return Countif.CmpOp.OP_EQ;
				case '>':
					if (length > 1)
					{
						char c = value[1];
						if (c == '=')
						{
							return Countif.CmpOp.OP_GE;
						}
					}
					return Countif.CmpOp.OP_GT;
				default:
					return Countif.CmpOp.OP_NONE;
				}
			}

			// Token: 0x0600133C RID: 4924 RVA: 0x000321F0 File Offset: 0x000303F0
			public bool Evaluate(bool cmpResult)
			{
				switch (this._code)
				{
				case 0:
				case 1:
					return cmpResult;
				case 2:
					return !cmpResult;
				default:
					throw new Exception("Cannot call bool Evaluate on non-equality operator '" + this._representation + "'");
				}
			}

			// Token: 0x0600133D RID: 4925 RVA: 0x0003223C File Offset: 0x0003043C
			public bool Evaluate(int cmpResult)
			{
				switch (this._code)
				{
				case 0:
				case 1:
					return cmpResult == 0;
				case 2:
					return cmpResult == 0;
				case 3:
					return cmpResult <= 0;
				case 4:
					return cmpResult < 0;
				case 5:
					return cmpResult > 0;
				case 6:
					return cmpResult <= 0;
				default:
					throw new Exception("Cannot call bool Evaluate on non-equality operator '" + this._representation + "'");
				}
			}

			// Token: 0x0600133E RID: 4926 RVA: 0x000322B4 File Offset: 0x000304B4
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [").Append(this._representation).Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000878 RID: 2168
			public const int NONE = 0;

			// Token: 0x04000879 RID: 2169
			public const int EQ = 1;

			// Token: 0x0400087A RID: 2170
			public const int NE = 2;

			// Token: 0x0400087B RID: 2171
			public const int LE = 3;

			// Token: 0x0400087C RID: 2172
			public const int LT = 4;

			// Token: 0x0400087D RID: 2173
			public const int GT = 5;

			// Token: 0x0400087E RID: 2174
			public const int GE = 6;

			// Token: 0x0400087F RID: 2175
			public static Countif.CmpOp OP_NONE = Countif.CmpOp.op("", 0);

			// Token: 0x04000880 RID: 2176
			public static Countif.CmpOp OP_EQ = Countif.CmpOp.op("=", 1);

			// Token: 0x04000881 RID: 2177
			public static Countif.CmpOp OP_NE = Countif.CmpOp.op("<>", 2);

			// Token: 0x04000882 RID: 2178
			public static Countif.CmpOp OP_LE = Countif.CmpOp.op("<=", 3);

			// Token: 0x04000883 RID: 2179
			public static Countif.CmpOp OP_LT = Countif.CmpOp.op("<", 4);

			// Token: 0x04000884 RID: 2180
			public static Countif.CmpOp OP_GT = Countif.CmpOp.op(">", 5);

			// Token: 0x04000885 RID: 2181
			public static Countif.CmpOp OP_GE = Countif.CmpOp.op(">=", 6);

			// Token: 0x04000886 RID: 2182
			private string _representation;

			// Token: 0x04000887 RID: 2183
			private int _code;
		}

		// Token: 0x0200021C RID: 540
		private class NumberMatcher : I_MatchPredicate
		{
			// Token: 0x06001340 RID: 4928 RVA: 0x00032381 File Offset: 0x00030581
			public NumberMatcher(double value, Countif.CmpOp optr)
			{
				this._value = value;
				this._operator = optr;
			}

			// Token: 0x06001341 RID: 4929 RVA: 0x00032398 File Offset: 0x00030598
			public bool Matches(ValueEval x)
			{
				double num2;
				if (x is StringEval)
				{
					StringEval stringEval = (StringEval)x;
					double num = OperandResolver.ParseDouble(stringEval.StringValue);
					if (double.IsNaN(num))
					{
						return false;
					}
					num2 = num;
				}
				else
				{
					if (!(x is NumberEval))
					{
						return false;
					}
					NumberEval numberEval = (NumberEval)x;
					num2 = numberEval.NumberValue;
				}
				return this._operator.Evaluate(num2.CompareTo(this._value));
			}

			// Token: 0x04000888 RID: 2184
			private double _value;

			// Token: 0x04000889 RID: 2185
			private Countif.CmpOp _operator;
		}

		// Token: 0x0200021D RID: 541
		private class BooleanMatcher : I_MatchPredicate
		{
			// Token: 0x06001342 RID: 4930 RVA: 0x00032400 File Offset: 0x00030600
			public BooleanMatcher(bool value, Countif.CmpOp optr)
			{
				this._value = Countif.BooleanMatcher.BoolToInt(new bool?(value));
				this._operator = optr;
			}

			// Token: 0x06001343 RID: 4931 RVA: 0x00032420 File Offset: 0x00030620
			private static int BoolToInt(bool? value)
			{
				if (value == null)
				{
					throw new ArgumentException("null Boolean cannot be converted to Integer");
				}
				if (!(value == true))
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x06001344 RID: 4932 RVA: 0x0003245C File Offset: 0x0003065C
			public bool Matches(ValueEval x)
			{
				if (x is StringEval)
				{
					return false;
				}
				if (x is BoolEval)
				{
					BoolEval boolEval = (BoolEval)x;
					int num = Countif.BooleanMatcher.BoolToInt(new bool?(boolEval.BooleanValue));
					return this._operator.Evaluate(num - this._value);
				}
				return false;
			}

			// Token: 0x0400088A RID: 2186
			private int _value;

			// Token: 0x0400088B RID: 2187
			private Countif.CmpOp _operator;
		}

		// Token: 0x0200021E RID: 542
		private class StringMatcher : I_MatchPredicate
		{
			// Token: 0x06001345 RID: 4933 RVA: 0x000324AC File Offset: 0x000306AC
			public StringMatcher(string value, Countif.CmpOp optr)
			{
				this._value = value;
				this._operator = optr;
				switch (optr.Code)
				{
				case 0:
				case 1:
				case 2:
					this._pattern = Countif.StringMatcher.GetWildCardPattern(value);
					return;
				default:
					this._pattern = null;
					return;
				}
			}

			// Token: 0x06001346 RID: 4934 RVA: 0x000324FC File Offset: 0x000306FC
			public bool Matches(ValueEval x)
			{
				if (x is BlankEval)
				{
					switch (this._operator.Code)
					{
					case 0:
					case 1:
						return this._value.Length == 0;
					default:
						return false;
					}
				}
				else
				{
					if (!(x is StringEval))
					{
						return false;
					}
					string stringValue = ((StringEval)x).StringValue;
					if ((stringValue.Length < 1 && this._value.Length < 1) || this._value == "<>")
					{
						switch (this._operator.Code)
						{
						case 0:
							return true;
						case 1:
							return false;
						case 2:
							return true;
						default:
							return false;
						}
					}
					else
					{
						if (this._pattern != null)
						{
							return this._operator.Evaluate(this._pattern.IsMatch(stringValue));
						}
						return this._operator.Evaluate(stringValue.CompareTo(this._value));
					}
				}
			}

			// Token: 0x06001347 RID: 4935 RVA: 0x000325DC File Offset: 0x000307DC
			private static Regex GetWildCardPattern(string value)
			{
				int length = value.Length;
				StringBuilder stringBuilder = new StringBuilder(length);
				stringBuilder.Append("^");
				bool flag = false;
				int i = 0;
				while (i < length)
				{
					char c = value[i];
					char c2 = c;
					if (c2 <= '.')
					{
						switch (c2)
						{
						case '$':
						case '(':
						case ')':
							goto IL_F6;
						case '%':
						case '&':
						case '\'':
							goto IL_10B;
						case '*':
							flag = true;
							stringBuilder.Append(".*");
							break;
						default:
							if (c2 != '.')
							{
								goto IL_10B;
							}
							goto IL_F6;
						}
					}
					else if (c2 != '?')
					{
						switch (c2)
						{
						case '[':
						case ']':
						case '^':
							goto IL_F6;
						case '\\':
							goto IL_10B;
						default:
							if (c2 != '~')
							{
								goto IL_10B;
							}
							if (i + 1 < length)
							{
								c = value[i + 1];
								char c3 = c;
								if (c3 == '*' || c3 == '?')
								{
									flag = true;
									stringBuilder.Append("\\").Append(c);
									i++;
									break;
								}
							}
							stringBuilder.Append('~');
							break;
						}
					}
					else
					{
						flag = true;
						stringBuilder.Append('.');
					}
					IL_114:
					i++;
					continue;
					IL_F6:
					stringBuilder.Append("\\").Append(c);
					goto IL_114;
					IL_10B:
					stringBuilder.Append(c);
					goto IL_114;
				}
				stringBuilder.Append("$");
				if (flag)
				{
					return new Regex(stringBuilder.ToString());
				}
				return null;
			}

			// Token: 0x0400088C RID: 2188
			private string _value;

			// Token: 0x0400088D RID: 2189
			private Countif.CmpOp _operator;

			// Token: 0x0400088E RID: 2190
			private Regex _pattern;
		}
	}
}
