using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000439 RID: 1081
	public class Countif : Fixed2ArgFunction
	{
		// Token: 0x06002885 RID: 10373 RVA: 0x00083308 File Offset: 0x00081508
		private double CountMatchingCellsInArea(ValueEval rangeArg, IMatchPredicate criteriaPredicate)
		{
			if (rangeArg is RefEval)
			{
				return (double)CountUtils.CountMatchingCellsInRef((RefEval)rangeArg, criteriaPredicate);
			}
			if (rangeArg is ThreeDEval)
			{
				return (double)CountUtils.CountMatchingCellsInArea((ThreeDEval)rangeArg, criteriaPredicate);
			}
			throw new ArgumentException("Bad range arg type (" + rangeArg.GetType().Name + ")");
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x00083360 File Offset: 0x00081560
		private static ValueEval EvaluateCriteriaArg(ValueEval arg, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval result;
			try
			{
				result = OperandResolver.GetSingleValue(arg, srcRowIndex, (int)((short)srcColumnIndex));
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x00083394 File Offset: 0x00081594
		private static IMatchPredicate CreateGeneralMatchPredicate(StringEval stringEval)
		{
			string text = stringEval.StringValue;
			Countif.CmpOp @operator = Countif.CmpOp.GetOperator(text);
			text = text.Substring(@operator.Length);
			bool? flag = Countif.ParseBoolean(text);
			if (flag != null)
			{
				return new Countif.BooleanMatcher(flag.Value, @operator);
			}
			double num = OperandResolver.ParseDouble(text);
			if (!double.IsNaN(num))
			{
				return new Countif.NumberMatcher(num, @operator);
			}
			ErrorEval errorEval = Countif.ParseError(text);
			if (errorEval != null)
			{
				return new Countif.ErrorMatcher(errorEval.ErrorCode, @operator);
			}
			return new Countif.StringMatcher(text, @operator);
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00083414 File Offset: 0x00081614
		public static IMatchPredicate CreateCriteriaPredicate(ValueEval arg, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval valueEval = Countif.EvaluateCriteriaArg(arg, srcRowIndex, srcColumnIndex);
			if (valueEval is NumberEval)
			{
				return new Countif.NumberMatcher(((NumberEval)valueEval).NumberValue, Countif.CmpOp.OP_NONE);
			}
			if (valueEval is BoolEval)
			{
				return new Countif.BooleanMatcher(((BoolEval)valueEval).BooleanValue, Countif.CmpOp.OP_NONE);
			}
			if (valueEval is StringEval)
			{
				return Countif.CreateGeneralMatchPredicate((StringEval)valueEval);
			}
			if (valueEval is ErrorEval)
			{
				return new Countif.ErrorMatcher(((ErrorEval)valueEval).ErrorCode, Countif.CmpOp.OP_NONE);
			}
			if (valueEval == BlankEval.instance)
			{
				return null;
			}
			throw new Exception("Unexpected type for criteria (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x000834C4 File Offset: 0x000816C4
		private static ErrorEval ParseError(string value)
		{
			if (value.Length < 4 || value[0] != '#')
			{
				return null;
			}
			if (value.Equals("#NULL!"))
			{
				return ErrorEval.NULL_INTERSECTION;
			}
			if (value.Equals("#DIV/0!"))
			{
				return ErrorEval.DIV_ZERO;
			}
			if (value.Equals("#VALUE!"))
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (value.Equals("#REF!"))
			{
				return ErrorEval.REF_INVALID;
			}
			if (value.Equals("#NAME?"))
			{
				return ErrorEval.NAME_INVALID;
			}
			if (value.Equals("#NUM!"))
			{
				return ErrorEval.NUM_ERROR;
			}
			if (value.Equals("#N/A"))
			{
				return ErrorEval.NA;
			}
			return null;
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x00083570 File Offset: 0x00081770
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
			if ("TRUE".Equals(strRep, StringComparison.OrdinalIgnoreCase))
			{
				return new bool?(true);
			}
			goto IL_60;
			IL_4B:
			if ("FALSE".Equals(strRep, StringComparison.OrdinalIgnoreCase))
			{
				return new bool?(false);
			}
			IL_60:
			return null;
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x000835E8 File Offset: 0x000817E8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			IMatchPredicate matchPredicate = Countif.CreateCriteriaPredicate(arg1, srcRowIndex, srcColumnIndex);
			if (matchPredicate == null)
			{
				return NumberEval.ZERO;
			}
			double value = this.CountMatchingCellsInArea(arg0, matchPredicate);
			return new NumberEval(value);
		}

		// Token: 0x0200043A RID: 1082
		internal class CmpOp
		{
			// Token: 0x0600288D RID: 10381 RVA: 0x0008361F File Offset: 0x0008181F
			private static Countif.CmpOp op(string rep, int code)
			{
				return new Countif.CmpOp(rep, code);
			}

			// Token: 0x0600288E RID: 10382 RVA: 0x00083628 File Offset: 0x00081828
			private CmpOp(string representation, int code)
			{
				this._representation = representation;
				this._code = code;
			}

			// Token: 0x17000BC4 RID: 3012
			// (get) Token: 0x0600288F RID: 10383 RVA: 0x0008363E File Offset: 0x0008183E
			public int Length
			{
				get
				{
					return this._representation.Length;
				}
			}

			// Token: 0x17000BC5 RID: 3013
			// (get) Token: 0x06002890 RID: 10384 RVA: 0x0008364B File Offset: 0x0008184B
			public int Code
			{
				get
				{
					return this._code;
				}
			}

			// Token: 0x06002891 RID: 10385 RVA: 0x00083654 File Offset: 0x00081854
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

			// Token: 0x06002892 RID: 10386 RVA: 0x000836F0 File Offset: 0x000818F0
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

			// Token: 0x06002893 RID: 10387 RVA: 0x0008373C File Offset: 0x0008193C
			public bool Evaluate(int cmpResult)
			{
				switch (this._code)
				{
				case 0:
				case 1:
					return cmpResult == 0;
				case 2:
					return cmpResult != 0;
				case 3:
					return cmpResult <= 0;
				case 4:
					return cmpResult < 0;
				case 5:
					return cmpResult > 0;
				case 6:
					return cmpResult >= 0;
				default:
					throw new Exception("Cannot call bool Evaluate on non-equality operator '" + this._representation + "'");
				}
			}

			// Token: 0x06002894 RID: 10388 RVA: 0x000837B8 File Offset: 0x000819B8
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name);
				stringBuilder.Append(" [").Append(this._representation).Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x17000BC6 RID: 3014
			// (get) Token: 0x06002895 RID: 10389 RVA: 0x00083806 File Offset: 0x00081A06
			public string Representation
			{
				get
				{
					return this._representation;
				}
			}

			// Token: 0x0400136B RID: 4971
			public const int NONE = 0;

			// Token: 0x0400136C RID: 4972
			public const int EQ = 1;

			// Token: 0x0400136D RID: 4973
			public const int NE = 2;

			// Token: 0x0400136E RID: 4974
			public const int LE = 3;

			// Token: 0x0400136F RID: 4975
			public const int LT = 4;

			// Token: 0x04001370 RID: 4976
			public const int GT = 5;

			// Token: 0x04001371 RID: 4977
			public const int GE = 6;

			// Token: 0x04001372 RID: 4978
			public static readonly Countif.CmpOp OP_NONE = Countif.CmpOp.op("", 0);

			// Token: 0x04001373 RID: 4979
			public static readonly Countif.CmpOp OP_EQ = Countif.CmpOp.op("=", 1);

			// Token: 0x04001374 RID: 4980
			public static readonly Countif.CmpOp OP_NE = Countif.CmpOp.op("<>", 2);

			// Token: 0x04001375 RID: 4981
			public static readonly Countif.CmpOp OP_LE = Countif.CmpOp.op("<=", 3);

			// Token: 0x04001376 RID: 4982
			public static readonly Countif.CmpOp OP_LT = Countif.CmpOp.op("<", 4);

			// Token: 0x04001377 RID: 4983
			public static readonly Countif.CmpOp OP_GT = Countif.CmpOp.op(">", 5);

			// Token: 0x04001378 RID: 4984
			public static readonly Countif.CmpOp OP_GE = Countif.CmpOp.op(">=", 6);

			// Token: 0x04001379 RID: 4985
			private string _representation;

			// Token: 0x0400137A RID: 4986
			private int _code;
		}

		// Token: 0x0200043B RID: 1083
		internal abstract class MatcherBase : IMatchPredicate
		{
			// Token: 0x06002897 RID: 10391 RVA: 0x0008388D File Offset: 0x00081A8D
			protected MatcherBase(Countif.CmpOp operator1)
			{
				this._operator = operator1;
			}

			// Token: 0x17000BC7 RID: 3015
			// (get) Token: 0x06002898 RID: 10392 RVA: 0x0008389C File Offset: 0x00081A9C
			protected int Code
			{
				get
				{
					return this._operator.Code;
				}
			}

			// Token: 0x06002899 RID: 10393 RVA: 0x000838A9 File Offset: 0x00081AA9
			protected bool Evaluate(int cmpResult)
			{
				return this._operator.Evaluate(cmpResult);
			}

			// Token: 0x0600289A RID: 10394 RVA: 0x000838B7 File Offset: 0x00081AB7
			protected bool Evaluate(bool cmpResult)
			{
				return this._operator.Evaluate(cmpResult);
			}

			// Token: 0x0600289B RID: 10395 RVA: 0x000838C8 File Offset: 0x00081AC8
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._operator.Representation);
				stringBuilder.Append(this.ValueText);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x17000BC8 RID: 3016
			// (get) Token: 0x0600289C RID: 10396
			protected abstract string ValueText { get; }

			// Token: 0x0600289D RID: 10397
			public abstract bool Matches(ValueEval x);

			// Token: 0x0400137B RID: 4987
			private Countif.CmpOp _operator;
		}

		// Token: 0x0200043C RID: 1084
		private class ErrorMatcher : Countif.MatcherBase
		{
			// Token: 0x0600289E RID: 10398 RVA: 0x0008392A File Offset: 0x00081B2A
			public ErrorMatcher(int errorCode, Countif.CmpOp operator1) : base(operator1)
			{
				this._value = errorCode;
			}

			// Token: 0x17000BC9 RID: 3017
			// (get) Token: 0x0600289F RID: 10399 RVA: 0x0008393A File Offset: 0x00081B3A
			protected override string ValueText
			{
				get
				{
					return ErrorConstants.GetText(this._value);
				}
			}

			// Token: 0x060028A0 RID: 10400 RVA: 0x00083948 File Offset: 0x00081B48
			public override bool Matches(ValueEval x)
			{
				if (x is ErrorEval)
				{
					int errorCode = ((ErrorEval)x).ErrorCode;
					return base.Evaluate(errorCode - this._value);
				}
				return false;
			}

			// Token: 0x0400137C RID: 4988
			private int _value;
		}

		// Token: 0x0200043D RID: 1085
		private class NumberMatcher : Countif.MatcherBase
		{
			// Token: 0x060028A1 RID: 10401 RVA: 0x00083979 File Offset: 0x00081B79
			public NumberMatcher(double value, Countif.CmpOp optr) : base(optr)
			{
				this._value = value;
			}

			// Token: 0x060028A2 RID: 10402 RVA: 0x0008398C File Offset: 0x00081B8C
			public override bool Matches(ValueEval x)
			{
				if (x is StringEval)
				{
					switch (base.Code)
					{
					case 0:
					case 1:
					{
						StringEval stringEval = (StringEval)x;
						double num = OperandResolver.ParseDouble(stringEval.StringValue);
						return !double.IsNaN(num) && this._value == num;
					}
					case 2:
						return true;
					default:
						return false;
					}
				}
				else
				{
					if (x is NumberEval)
					{
						NumberEval numberEval = (NumberEval)x;
						return base.Evaluate(numberEval.NumberValue.CompareTo(this._value));
					}
					if (x is BlankEval)
					{
						int code = base.Code;
						return code == 2;
					}
					return false;
				}
			}

			// Token: 0x17000BCA RID: 3018
			// (get) Token: 0x060028A3 RID: 10403 RVA: 0x00083A2F File Offset: 0x00081C2F
			protected override string ValueText
			{
				get
				{
					return this._value.ToString(CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x0400137D RID: 4989
			private double _value;
		}

		// Token: 0x0200043E RID: 1086
		private class BooleanMatcher : Countif.MatcherBase
		{
			// Token: 0x060028A4 RID: 10404 RVA: 0x00083A41 File Offset: 0x00081C41
			public BooleanMatcher(bool value, Countif.CmpOp optr) : base(optr)
			{
				this._value = Countif.BooleanMatcher.BoolToInt(value);
			}

			// Token: 0x060028A5 RID: 10405 RVA: 0x00083A56 File Offset: 0x00081C56
			private static int BoolToInt(bool value)
			{
				if (!value)
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x060028A6 RID: 10406 RVA: 0x00083A60 File Offset: 0x00081C60
			public override bool Matches(ValueEval x)
			{
				if (x is StringEval)
				{
					return false;
				}
				if (x is BoolEval)
				{
					BoolEval boolEval = (BoolEval)x;
					int num = Countif.BooleanMatcher.BoolToInt(boolEval.BooleanValue);
					return base.Evaluate(num - this._value);
				}
				if (x is BlankEval)
				{
					int code = base.Code;
					return code == 2;
				}
				if (x is NumberEval)
				{
					int code2 = base.Code;
					return code2 == 2;
				}
				return false;
			}

			// Token: 0x17000BCB RID: 3019
			// (get) Token: 0x060028A7 RID: 10407 RVA: 0x00083AD2 File Offset: 0x00081CD2
			protected override string ValueText
			{
				get
				{
					if (this._value != 1)
					{
						return "FALSE";
					}
					return "TRUE";
				}
			}

			// Token: 0x0400137E RID: 4990
			private int _value;
		}

		// Token: 0x0200043F RID: 1087
		internal class StringMatcher : Countif.MatcherBase
		{
			// Token: 0x060028A8 RID: 10408 RVA: 0x00083AE8 File Offset: 0x00081CE8
			public StringMatcher(string value, Countif.CmpOp optr) : base(optr)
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

			// Token: 0x060028A9 RID: 10409 RVA: 0x00083B3C File Offset: 0x00081D3C
			public override bool Matches(ValueEval x)
			{
				if (x is BlankEval)
				{
					switch (this._operator.Code)
					{
					case 0:
					case 1:
						return this._value.Length == 0;
					case 2:
						return this._value.Length != 0;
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
					if (stringValue.Length < 1 && this._value.Length < 1)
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
							return base.Evaluate(this._pattern.IsMatch(stringValue));
						}
						return base.Evaluate(string.Compare(stringValue, this._value, StringComparison.CurrentCultureIgnoreCase));
					}
				}
			}

			// Token: 0x060028AA RID: 10410 RVA: 0x00083C18 File Offset: 0x00081E18
			internal static Regex GetWildCardPattern(string value)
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
							goto IL_FA;
						case '%':
						case '&':
						case '\'':
							goto IL_10F;
						case '*':
							flag = true;
							stringBuilder.Append(".*");
							break;
						default:
							if (c2 != '.')
							{
								goto IL_10F;
							}
							goto IL_FA;
						}
					}
					else if (c2 != '?')
					{
						switch (c2)
						{
						case '[':
						case ']':
						case '^':
							goto IL_FA;
						case '\\':
							goto IL_10F;
						default:
							if (c2 != '~')
							{
								goto IL_10F;
							}
							if (i + 1 < length)
							{
								c = value[i + 1];
								char c3 = c;
								if (c3 == '*' || c3 == '?')
								{
									flag = true;
									stringBuilder.Append('[').Append(c).Append(']');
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
					IL_118:
					i++;
					continue;
					IL_FA:
					stringBuilder.Append("\\").Append(c);
					goto IL_118;
					IL_10F:
					stringBuilder.Append(c);
					goto IL_118;
				}
				stringBuilder.Append("$");
				if (flag)
				{
					return new Regex(stringBuilder.ToString(), RegexOptions.IgnoreCase);
				}
				return null;
			}

			// Token: 0x17000BCC RID: 3020
			// (get) Token: 0x060028AB RID: 10411 RVA: 0x00083D65 File Offset: 0x00081F65
			protected override string ValueText
			{
				get
				{
					if (this._pattern == null)
					{
						return this._value;
					}
					return this._pattern.ToString();
				}
			}

			// Token: 0x0400137F RID: 4991
			private string _value;

			// Token: 0x04001380 RID: 4992
			private Countif.CmpOp _operator;

			// Token: 0x04001381 RID: 4993
			private Regex _pattern;
		}
	}
}
