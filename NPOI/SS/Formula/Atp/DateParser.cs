using System;
using NPOI.SS.Formula.Eval;
using NPOI.Util;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x02000088 RID: 136
	public class DateParser
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		private DateParser()
		{
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000D2CC File Offset: 0x0000B4CC
		public static DateTime ParseDate(string strVal)
		{
			string[] array = strVal.Split("-/".ToCharArray());
			if (array.Length != 3)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			string text = array[2];
			int num = text.IndexOf(' ');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			int num2;
			int num3;
			int num4;
			try
			{
				num2 = int.Parse(array[0]);
				num3 = int.Parse(array[1]);
				num4 = int.Parse(text);
			}
			catch (FormatException)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			if (num2 < 0 || num3 < 0 || num4 < 0 || (num2 > 12 && num3 > 12 && num4 > 12))
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			if (num2 >= 1900 && num2 < 9999)
			{
				return DateParser.MakeDate(num2, num3, num4);
			}
			throw new RuntimeException("Unable to determine date format for text '" + strVal + "'");
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		private static DateTime MakeDate(int year, int month, int day)
		{
			if (month < 1 || month > 12)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			DateTime dateTime = new DateTime(year, month, 1, 0, 0, 0);
			int day2 = dateTime.AddMonths(1).AddDays(-1.0).Day;
			if (day < 1 || day > day2)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return new DateTime(year, month, day);
		}

		// Token: 0x040002F7 RID: 759
		public DateParser instance = new DateParser();
	}
}
