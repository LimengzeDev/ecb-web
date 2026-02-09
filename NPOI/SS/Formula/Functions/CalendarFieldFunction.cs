using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000428 RID: 1064
	public class CalendarFieldFunction : Fixed1ArgFunction
	{
		// Token: 0x06002856 RID: 10326 RVA: 0x00082D3E File Offset: 0x00080F3E
		private CalendarFieldFunction(int dateFieldId)
		{
			this._dateFieldId = dateFieldId;
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x00082D50 File Offset: 0x00080F50
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double num;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToDouble(singleValue);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (num < 0.0)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval((double)this.GetCalField(num));
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x00082DAC File Offset: 0x00080FAC
		private int GetCalField(double serialDate)
		{
			if ((int)serialDate == 0)
			{
				switch (this._dateFieldId)
				{
				case 1:
					return 1900;
				case 2:
					return 1;
				case 3:
					return 0;
				}
			}
			DateTime javaCalendar = DateUtil.GetJavaCalendar(serialDate + 5.78125E-06, false);
			int result = 0;
			if (this._dateFieldId == 1)
			{
				result = javaCalendar.Year;
			}
			else if (this._dateFieldId == 2)
			{
				result = javaCalendar.Month;
			}
			else if (this._dateFieldId == 3)
			{
				result = javaCalendar.Day;
			}
			else if (this._dateFieldId == 4)
			{
				result = javaCalendar.Hour;
			}
			else if (this._dateFieldId == 5)
			{
				result = javaCalendar.Minute;
			}
			else if (this._dateFieldId == 6)
			{
				result = javaCalendar.Second;
			}
			return result;
		}

		// Token: 0x04001357 RID: 4951
		public const int YEAR_ID = 1;

		// Token: 0x04001358 RID: 4952
		public const int MONTH_ID = 2;

		// Token: 0x04001359 RID: 4953
		public const int DAY_OF_MONTH_ID = 3;

		// Token: 0x0400135A RID: 4954
		public const int HOUR_OF_DAY_ID = 4;

		// Token: 0x0400135B RID: 4955
		public const int MINUTE_ID = 5;

		// Token: 0x0400135C RID: 4956
		public const int SECOND_ID = 6;

		// Token: 0x0400135D RID: 4957
		public static readonly Function YEAR = new CalendarFieldFunction(1);

		// Token: 0x0400135E RID: 4958
		public static readonly Function MONTH = new CalendarFieldFunction(2);

		// Token: 0x0400135F RID: 4959
		public static readonly Function DAY = new CalendarFieldFunction(3);

		// Token: 0x04001360 RID: 4960
		public static readonly Function HOUR = new CalendarFieldFunction(4);

		// Token: 0x04001361 RID: 4961
		public static readonly Function MINUTE = new CalendarFieldFunction(5);

		// Token: 0x04001362 RID: 4962
		public static readonly Function SECOND = new CalendarFieldFunction(6);

		// Token: 0x04001363 RID: 4963
		private int _dateFieldId;
	}
}
