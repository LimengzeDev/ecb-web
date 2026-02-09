using System;
using System.Globalization;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BF RID: 1215
	public class Value : Fixed1ArgFunction
	{
		// Token: 0x06002A63 RID: 10851 RVA: 0x000891D4 File Offset: 0x000873D4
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

		// Token: 0x06002A64 RID: 10852 RVA: 0x0008922C File Offset: 0x0008742C
		private static double ConvertTextToNumber(string strText)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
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
							goto IL_9F;
						case '-':
							if (flag3 || flag2)
							{
								return double.NaN;
							}
							flag3 = true;
							goto IL_9F;
						}
						return double.NaN;
					}
					if (flag)
					{
						return double.NaN;
					}
					flag = true;
				}
				IL_9F:;
			}
			if (i >= length)
			{
				if (flag || flag3 || flag2)
				{
					return double.NaN;
				}
				return 0.0;
			}
			else
			{
				bool flag5 = false;
				int num = -32768;
				StringBuilder stringBuilder = new StringBuilder(length);
				while (i < length)
				{
					char c3 = strText[i];
					if (!char.IsDigit(c3))
					{
						char c4 = c3;
						if (c4 <= '%')
						{
							if (c4 != ' ')
							{
								if (c4 == '%')
								{
									flag4 = true;
									goto IL_220;
								}
							}
							else
							{
								string text = strText.Substring(i).Trim();
								if (text.Equals("%"))
								{
									flag4 = true;
									goto IL_220;
								}
								if (text.Length > 0)
								{
									return double.NaN;
								}
								goto IL_220;
							}
						}
						else
						{
							switch (c4)
							{
							case ',':
							{
								if (flag5)
								{
									return double.NaN;
								}
								int num2 = i - num;
								if (num2 < 4)
								{
									return double.NaN;
								}
								num = i;
								goto IL_220;
							}
							case '-':
								break;
							case '.':
								if (flag5)
								{
									return double.NaN;
								}
								if (i - num < 4)
								{
									return double.NaN;
								}
								flag5 = true;
								stringBuilder.Append('.');
								goto IL_220;
							default:
								if (c4 == 'E' || c4 == 'e')
								{
									if (i - num < 4)
									{
										return double.NaN;
									}
									stringBuilder.Append(strText.Substring(i));
									i = length;
									goto IL_220;
								}
								break;
							}
						}
						return double.NaN;
					}
					stringBuilder.Append(c3);
					IL_220:
					i++;
				}
				if (!flag5 && i - num < 4)
				{
					return double.NaN;
				}
				double num3;
				try
				{
					num3 = double.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					return double.NaN;
				}
				double num4 = flag3 ? (-num3) : num3;
				if (!flag4)
				{
					return num4;
				}
				return num4 / 100.0;
			}
		}

		// Token: 0x040013D0 RID: 5072
		private const int MIN_DISTANCE_BETWEEN_THOUSANDS_SEPARATOR = 4;

		// Token: 0x040013D1 RID: 5073
		private const double ZERO = 0.0;
	}
}
