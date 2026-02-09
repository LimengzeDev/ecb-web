using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000234 RID: 564
	public class EDate : FreeRefFunction
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x0004AFBF File Offset: 0x000491BF
		internal EDate()
		{
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0004AFC8 File Offset: 0x000491C8
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				double value = this.GetValue(args[0]);
				int months = (int)this.GetValue(args[1]);
				DateTime date = DateUtil.GetJavaDate(value).AddMonths(months);
				double excelDate = DateUtil.GetExcelDate(date);
				NumericFunction.CheckValue(excelDate);
				result = new NumberEval(excelDate);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0004B040 File Offset: 0x00049240
		private double GetValue(ValueEval arg)
		{
			if (arg is NumberEval)
			{
				return ((NumberEval)arg).NumberValue;
			}
			if (arg is BlankEval)
			{
				return 0.0;
			}
			if (arg is RefEval)
			{
				RefEval refEval = (RefEval)arg;
				if (refEval.NumberOfSheets > 1)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				ValueEval innerValueEval = refEval.GetInnerValueEval(refEval.FirstSheetIndex);
				if (innerValueEval is NumberEval)
				{
					return ((NumberEval)innerValueEval).NumberValue;
				}
				if (innerValueEval is BlankEval)
				{
					return 0.0;
				}
			}
			throw new EvaluationException(ErrorEval.VALUE_INVALID);
		}

		// Token: 0x04000B7A RID: 2938
		public static FreeRefFunction Instance = new EDate();
	}
}
