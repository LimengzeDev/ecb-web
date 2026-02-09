using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002A3 RID: 675
	public class OperandResolver
	{
		// Token: 0x0600181F RID: 6175 RVA: 0x000437D5 File Offset: 0x000419D5
		private OperandResolver()
		{
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x000437E0 File Offset: 0x000419E0
		public static ValueEval GetSingleValue(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval valueEval;
			if (arg is RefEval)
			{
				valueEval = ((RefEval)arg).InnerValueEval;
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

		// Token: 0x06001821 RID: 6177 RVA: 0x00043834 File Offset: 0x00041A34
		public static ValueEval ChooseSingleElementFromArea(AreaEval ae, int srcCellRow, int srcCellCol)
		{
			ValueEval valueEval = OperandResolver.ChooseSingleElementFromAreaInternal(ae, srcCellRow, srcCellCol);
			if (valueEval == null)
			{
				valueEval = BlankEval.instance;
			}
			if (valueEval is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)valueEval);
			}
			return valueEval;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x00043868 File Offset: 0x00041A68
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
				return ae.GetValueAt(srcCellRow, ae.FirstColumn);
			}
			else if (!ae.IsRow)
			{
				if (ae.ContainsRow(srcCellRow) && ae.ContainsColumn(srcCellCol))
				{
					return ae.GetValueAt(ae.FirstRow, ae.FirstColumn);
				}
				throw EvaluationException.InvalidValue();
			}
			else
			{
				if (!ae.ContainsColumn(srcCellCol))
				{
					throw EvaluationException.InvalidValue();
				}
				return ae.GetValueAt(ae.FirstRow, srcCellCol);
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000438FC File Offset: 0x00041AFC
		public static int CoerceValueToInt(ValueEval ev)
		{
			if (ev == BlankEval.instance)
			{
				return 0;
			}
			double d = OperandResolver.CoerceValueToDouble(ev);
			return (int)Math.Floor(d);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00043924 File Offset: 0x00041B24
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

		// Token: 0x06001825 RID: 6181 RVA: 0x000439A0 File Offset: 0x00041BA0
		public static double ParseDouble(string pText)
		{
			string text = pText.Trim();
			if (text.Length < 1)
			{
				return double.NaN;
			}
			bool flag = true;
			if (text[0] == '-')
			{
				flag = false;
				text = text.Substring(1).Trim();
			}
			if (!char.IsDigit(text[0]))
			{
				return double.NaN;
			}
			double num;
			try
			{
				num = double.Parse(text);
			}
			catch
			{
				return double.NaN;
			}
			if (!flag)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00043A2C File Offset: 0x00041C2C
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

		// Token: 0x06001827 RID: 6183 RVA: 0x00043A7C File Offset: 0x00041C7C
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
				if (stringValue.Equals("true", StringComparison.InvariantCultureIgnoreCase))
				{
					return new bool?(true);
				}
				if (stringValue.Equals("false", StringComparison.InvariantCultureIgnoreCase))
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
	}
}
