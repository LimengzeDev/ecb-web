using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000453 RID: 1107
	public class Indirect : FreeRefFunction
	{
		// Token: 0x060028F7 RID: 10487 RVA: 0x00084D1D File Offset: 0x00082F1D
		private Indirect()
		{
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x00084D28 File Offset: 0x00082F28
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length < 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text;
			bool isA1style;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(args[0], ec.RowIndex, ec.ColumnIndex);
				text = OperandResolver.CoerceValueToString(singleValue);
				switch (args.Length)
				{
				case 1:
					isA1style = true;
					break;
				case 2:
					isA1style = Indirect.EvaluateBooleanArg(args[1], ec);
					break;
				default:
					return ErrorEval.VALUE_INVALID;
				}
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return Indirect.EvaluateIndirect(ec, text, isA1style);
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x00084DB8 File Offset: 0x00082FB8
		private static bool EvaluateBooleanArg(ValueEval arg, OperationEvaluationContext ec)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, ec.RowIndex, ec.ColumnIndex);
			return singleValue != BlankEval.instance && singleValue != MissingArgEval.instance && OperandResolver.CoerceValueToBoolean(singleValue, false).Value;
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x00084DFC File Offset: 0x00082FFC
		private static ValueEval EvaluateIndirect(OperationEvaluationContext ec, string text, bool isA1style)
		{
			int num = text.LastIndexOf('!');
			string workbookName;
			string sheetName;
			string text2;
			if (num < 0)
			{
				workbookName = null;
				sheetName = null;
				text2 = text;
			}
			else
			{
				string[] array = Indirect.ParseWorkbookAndSheetName(text.Substring(0, num));
				if (array == null)
				{
					return ErrorEval.REF_INVALID;
				}
				workbookName = array[0];
				sheetName = array[1];
				text2 = text.Substring(num + 1);
			}
			int num2 = text2.IndexOf(':');
			string refStrPart;
			string refStrPart2;
			if (num2 < 0)
			{
				refStrPart = text2.Trim();
				refStrPart2 = null;
			}
			else
			{
				refStrPart = text2.Substring(0, num2).Trim();
				refStrPart2 = text2.Substring(num2 + 1).Trim();
			}
			return ec.GetDynamicReference(workbookName, sheetName, refStrPart, refStrPart2, isA1style);
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x00084E98 File Offset: 0x00083098
		private static string[] ParseWorkbookAndSheetName(string text)
		{
			int num = text.Length - 1;
			if (num < 0)
			{
				return null;
			}
			if (Indirect.CanTrim(text))
			{
				return null;
			}
			char c = text[0];
			if (char.IsWhiteSpace(c))
			{
				return null;
			}
			if (c == '\'')
			{
				if (text[num] != '\'')
				{
					return null;
				}
				c = text[1];
				if (char.IsWhiteSpace(c))
				{
					return null;
				}
				string text2;
				int num3;
				if (c == '[')
				{
					int num2 = text.ToString().LastIndexOf(']');
					if (num2 < 0)
					{
						return null;
					}
					text2 = Indirect.UnescapeString(text.Substring(2, num2 - 2));
					if (text2 == null || Indirect.CanTrim(text2))
					{
						return null;
					}
					num3 = num2 + 1;
				}
				else
				{
					text2 = null;
					num3 = 1;
				}
				string text3 = Indirect.UnescapeString(text.Substring(num3, num - num3));
				if (text3 == null)
				{
					return null;
				}
				return new string[]
				{
					text2,
					text3
				};
			}
			else
			{
				if (c != '[')
				{
					return new string[]
					{
						null,
						text.ToString()
					};
				}
				int num4 = text.ToString().LastIndexOf(']');
				if (num4 < 0)
				{
					return null;
				}
				string text4 = text.Substring(1, num4 - 1);
				if (Indirect.CanTrim(text4))
				{
					return null;
				}
				string text5 = text.Substring(num4 + 1);
				if (Indirect.CanTrim(text5))
				{
					return null;
				}
				return new string[]
				{
					text4.ToString(),
					text5.ToString()
				};
			}
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x00084FE8 File Offset: 0x000831E8
		private static string UnescapeString(string text)
		{
			int length = text.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			for (int i = 0; i < length; i++)
			{
				char c = text[i];
				if (c == '\'')
				{
					i++;
					if (i >= length)
					{
						return null;
					}
					c = text[i];
					if (c != '\'')
					{
						return null;
					}
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x00085044 File Offset: 0x00083244
		private static bool CanTrim(string text)
		{
			int num = text.Length - 1;
			return num >= 0 && (char.IsWhiteSpace(text[0]) || char.IsWhiteSpace(text[num]));
		}

		// Token: 0x0400138B RID: 5003
		public static FreeRefFunction instance = new Indirect();
	}
}
