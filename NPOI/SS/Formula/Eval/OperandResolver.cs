using System;
using System.Globalization;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E7 RID: 999
	public class OperandResolver
	{
		// Token: 0x06002747 RID: 10055 RVA: 0x0007EDA3 File Offset: 0x0007CFA3
		private OperandResolver()
		{
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x0007EDAC File Offset: 0x0007CFAC
		public static ValueEval GetSingleValue(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval valueEval;
			if (arg is RefEval)
			{
				valueEval = OperandResolver.ChooseSingleElementFromRef((RefEval)arg);
			}
			else if (arg is AreaEval)
			{
				valueEval = OperandResolver.ChooseSingleElementFromArea((AreaEval)arg, srcCellRow, srcCellCol);
			}
			else
			{
				valueEval = arg;
			}
			if (valueEval is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)valueEval);
			}
			return valueEval;
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0007EE00 File Offset: 0x0007D000
		public static ValueEval ChooseSingleElementFromArea(AreaEval ae, int srcCellRow, int srcCellCol)
		{
			ValueEval valueEval = OperandResolver.ChooseSingleElementFromAreaInternal(ae, srcCellRow, srcCellCol);
			if (valueEval is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)valueEval);
			}
			return valueEval;
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0007EE2C File Offset: 0x0007D02C
		private static ValueEval ChooseSingleElementFromAreaInternal(AreaEval ae, int srcCellRow, int srcCellCol)
		{
			if (ae.IsColumn)
			{
				if (ae.IsRow)
				{
					return ae.GetRelativeValue(0, 0);
				}
				if (!ae.ContainsRow(srcCellRow))
				{
					throw EvaluationException.InvalidValue();
				}
				return ae.GetAbsoluteValue(srcCellRow, ae.FirstColumn);
			}
			else if (!ae.IsRow)
			{
				if (ae.ContainsRow(srcCellRow) && ae.ContainsColumn(srcCellCol))
				{
					return ae.GetAbsoluteValue(ae.FirstRow, ae.FirstColumn);
				}
				throw EvaluationException.InvalidValue();
			}
			else
			{
				if (!ae.ContainsColumn(srcCellCol))
				{
					throw EvaluationException.InvalidValue();
				}
				return ae.GetAbsoluteValue(ae.FirstRow, srcCellCol);
			}
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0007EEBE File Offset: 0x0007D0BE
		private static ValueEval ChooseSingleElementFromRef(RefEval ref1)
		{
			return ref1.GetInnerValueEval(ref1.FirstSheetIndex);
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0007EECC File Offset: 0x0007D0CC
		public static int CoerceValueToInt(ValueEval ev)
		{
			if (ev == BlankEval.instance)
			{
				return 0;
			}
			double d = OperandResolver.CoerceValueToDouble(ev);
			return (int)Math.Floor(d);
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0007EEF4 File Offset: 0x0007D0F4
		public static double CoerceValueToDouble(ValueEval ev)
		{
			if (ev == BlankEval.instance)
			{
				return 0.0;
			}
			if (ev is NumericValueEval)
			{
				return ((NumericValueEval)ev).NumberValue;
			}
			if (!(ev is StringEval))
			{
				throw new Exception("Unexpected arg eval type (" + ev.GetType().Name + ")");
			}
			double num = OperandResolver.ParseDouble(((StringEval)ev).StringValue);
			if (double.IsNaN(num))
			{
				throw EvaluationException.InvalidValue();
			}
			return num;
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0007EF70 File Offset: 0x0007D170
		public static double ParseDouble(string pText)
		{
			double result;
			try
			{
				double num = double.Parse(pText, CultureInfo.CurrentCulture);
				if (double.IsInfinity(num))
				{
					result = double.NaN;
				}
				else
				{
					result = num;
				}
			}
			catch (Exception)
			{
				result = double.NaN;
			}
			return result;
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
		public static string CoerceValueToString(ValueEval ve)
		{
			if (ve is StringValueEval)
			{
				StringValueEval stringValueEval = (StringValueEval)ve;
				return stringValueEval.StringValue;
			}
			if (ve is BlankEval)
			{
				return "";
			}
			throw new ArgumentException("Unexpected eval class (" + ve.GetType().Name + ")");
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x0007F010 File Offset: 0x0007D210
		public static bool? CoerceValueToBoolean(ValueEval ve, bool stringsAreBlanks)
		{
			if (ve == null || ve == BlankEval.instance)
			{
				return null;
			}
			if (ve is BoolEval)
			{
				return new bool?(((BoolEval)ve).BooleanValue);
			}
			if (ve is StringEval)
			{
				if (stringsAreBlanks)
				{
					return null;
				}
				string stringValue = ((StringEval)ve).StringValue;
				if (stringValue.Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					return new bool?(true);
				}
				if (stringValue.Equals("false", StringComparison.OrdinalIgnoreCase))
				{
					return new bool?(false);
				}
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			else if (ve is NumericValueEval)
			{
				NumericValueEval numericValueEval = (NumericValueEval)ve;
				double numberValue = numericValueEval.NumberValue;
				if (double.IsNaN(numberValue))
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				return new bool?(numberValue != 0.0);
			}
			else
			{
				if (ve is ErrorEval)
				{
					throw new EvaluationException((ErrorEval)ve);
				}
				throw new InvalidOperationException("Unexpected eval (" + ve.GetType().Name + ")");
			}
		}

		// Token: 0x040012FB RID: 4859
		private const string Digits = "\\d+";

		// Token: 0x040012FC RID: 4860
		private const string Exp = "[eE][+-]?\\d+";

		// Token: 0x040012FD RID: 4861
		private const string fpRegex = "[\\x00-\\x20]*[+-]?((((\\d+(\\.)?(\\d+?)([eE][+-]?\\d+)?)|(\\.(\\d+)([eE][+-]?\\d+)?))))[\\x00-\\x20]*";
	}
}
