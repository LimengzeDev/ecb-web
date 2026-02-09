using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000CA RID: 202
	public class CalendarFieldFunction : Function
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x0000F0A9 File Offset: 0x0000D2A9
		private CalendarFieldFunction(int dateFieldId, bool needsOneBaseAdjustment)
		{
			this._dateFieldId = dateFieldId;
			this._needsOneBaseAdjustment = needsOneBaseAdjustment;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
		public ValueEval Evaluate(ValueEval[] operands, int srcCellRow, int srcCellCol)
		{
			if (operands.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int num;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(operands[0], srcCellRow, srcCellCol);
				num = OperandResolver.CoerceValueToInt(singleValue);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (num < 0)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval((double)this.GetCalField(num));
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0000F120 File Offset: 0x0000D320
		private int GetCalField(int serialDay)
		{
			if (serialDay != 0)
			{
				DateTime javaDate = DateUtil.GetJavaDate((double)serialDay, false);
				int num = 0;
				if (this._dateFieldId == 1)
				{
					num = javaDate.Year;
				}
				else if (this._dateFieldId == 2)
				{
					num = javaDate.Month;
				}
				else if (this._dateFieldId == 3)
				{
					num = javaDate.Day;
				}
				if (this._needsOneBaseAdjustment)
				{
					num++;
				}
				return num;
			}
			switch (this._dateFieldId)
			{
			case 1:
				return 1900;
			case 2:
				return 1;
			case 3:
				return 0;
			default:
				throw new InvalidOperationException("bad date field " + this._dateFieldId);
			}
		}

		// Token: 0x040002DD RID: 733
		public const int YEAR_ID = 1;

		// Token: 0x040002DE RID: 734
		public const int MONTH_ID = 2;

		// Token: 0x040002DF RID: 735
		public const int DAY_OF_MONTH_ID = 3;

		// Token: 0x040002E0 RID: 736
		public static Function YEAR = new CalendarFieldFunction(1, false);

		// Token: 0x040002E1 RID: 737
		public static Function MONTH = new CalendarFieldFunction(2, true);

		// Token: 0x040002E2 RID: 738
		public static Function DAY = new CalendarFieldFunction(3, false);

		// Token: 0x040002E3 RID: 739
		private int _dateFieldId;

		// Token: 0x040002E4 RID: 740
		private bool _needsOneBaseAdjustment;
	}
}
