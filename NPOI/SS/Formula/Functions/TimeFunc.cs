using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BD RID: 1213
	public class TimeFunc : Fixed3ArgFunction
	{
		// Token: 0x06002A5D RID: 10845 RVA: 0x000890D0 File Offset: 0x000872D0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			double value;
			try
			{
				value = this.Evaluate(this.EvalArg(arg0, srcRowIndex, srcColumnIndex), this.EvalArg(arg1, srcRowIndex, srcColumnIndex), this.EvalArg(arg2, srcRowIndex, srcColumnIndex));
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x00089128 File Offset: 0x00087328
		private int EvalArg(ValueEval arg, int srcRowIndex, int srcColumnIndex)
		{
			if (arg == MissingArgEval.instance)
			{
				return 0;
			}
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcRowIndex, srcColumnIndex);
			return OperandResolver.CoerceValueToInt(singleValue);
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x00089150 File Offset: 0x00087350
		private double Evaluate(int hours, int minutes, int seconds)
		{
			if (hours > 32767 || minutes > 32767 || seconds > 32767)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			int num = hours * 3600 + minutes * 60 + seconds;
			if (num < 0)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return (double)(num % 86400) / 86400.0;
		}

		// Token: 0x040013CC RID: 5068
		private const int SECONDS_PER_MINUTE = 60;

		// Token: 0x040013CD RID: 5069
		private const int SECONDS_PER_HOUR = 3600;

		// Token: 0x040013CE RID: 5070
		private const int HOURS_PER_DAY = 24;

		// Token: 0x040013CF RID: 5071
		private const int SECONDS_PER_DAY = 86400;
	}
}
