using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001A9 RID: 425
	public class Value : Fixed1ArgFunction
	{
		// Token: 0x0600106F RID: 4207 RVA: 0x0002B980 File Offset: 0x00029B80
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			string strText = OperandResolver.CoerceValueToString(singleValue);
			double num = Value.ConvertTextToNumber(strText);
			if (double.IsNaN(num))
			{
				return ErrorEval.VALUE_INVALID;
			}
			return new NumberEval(num);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0002B9D8 File Offset: 0x00029BD8
		private static double ConvertTextToNumber(string strText)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int length = strText.Length;
			int i;
			for (i = 0; i < length; i++)
			{
				char c = strText[i];
				if (char.IsDigit(c) || c == '.')
				{
					break;
				}
				char c2 = c;
				if (c2 != ' ')
				{
					if (c2 != '$')
					{
						switch (c2)
						{
						case '+':
							if (flag3 || flag2)
							{
								return double.NaN;
							}
							flag2 = true;
							goto IL_99;
						case '-':
							if (flag3 || flag2)
							{
								return double.NaN;
							}
							flag3 = true;
							goto IL_99;
						}
						return double.NaN;
					}
					if (flag)
					{
						return double.NaN;
					}
					flag = true;
				}
				IL_99:;
			}
			if (i >= length)
			{
				if (flag || flag3 || flag2)
				{
					return double.NaN;
				}
				return Value.ZERO;
			}
			else
			{
				bool flag4 = false;
				int num = -32768;
				StringBuilder stringBuilder = new StringBuilder(length);
				while (i < length)
				{
					char c3 = strText[i];
					if (!char.IsDigit(c3))
					{
						char c4 = c3;
						if (c4 <= '.')
						{
							if (c4 != ' ')
							{
								switch (c4)
								{
								case ',':
								{
									if (flag4)
									{
										return double.NaN;
									}
									int num2 = i - num;
									if (num2 < Value.MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR)
									{
										return double.NaN;
									}
									num = i;
									goto IL_1FC;
								}
								case '.':
									if (flag4)
									{
										return double.NaN;
									}
									if (i - num < Value.MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR)
									{
										return double.NaN;
									}
									flag4 = true;
									stringBuilder.Append('.');
									goto IL_1FC;
								}
							}
							else
							{
								string text = strText.Substring(i);
								if (text.Trim().Length > 0)
								{
									return double.NaN;
								}
								goto IL_1FC;
							}
						}
						else if (c4 == 'E' || c4 == 'e')
						{
							if (i - num < Value.MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR)
							{
								return double.NaN;
							}
							stringBuilder.Append(strText.Substring(i));
							i = length;
							goto IL_1FC;
						}
						return double.NaN;
					}
					stringBuilder.Append(c3);
					IL_1FC:
					i++;
				}
				if (!flag4 && i - num < Value.MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR)
				{
					return double.NaN;
				}
				double num3;
				try
				{
					num3 = double.Parse(stringBuilder.ToString());
				}
				catch (FormatException)
				{
					return double.NaN;
				}
				if (!flag3)
				{
					return num3;
				}
				return -num3;
			}
		}

		// Token: 0x0400072C RID: 1836
		private static int MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR = 4;

		// Token: 0x0400072D RID: 1837
		private static double ZERO = 0.0;
	}
}
