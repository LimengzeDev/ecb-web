using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F5 RID: 1013
	public abstract class TwoOperandNumericOperation : Fixed2ArgFunction
	{
		// Token: 0x06002783 RID: 10115 RVA: 0x0007F6CC File Offset: 0x0007D8CC
		protected double SingleOperandEvaluate(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToDouble(singleValue);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0007F6E8 File Offset: 0x0007D8E8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			try
			{
				double d = this.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double d2 = this.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				num = this.Evaluate(d, d2);
				if (num == 0.0 && !(this is SubtractEval))
				{
					return NumberEval.ZERO;
				}
				if (double.IsNaN(num) || double.IsInfinity(num))
				{
					return ErrorEval.NUM_ERROR;
				}
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x06002785 RID: 10117
		public abstract double Evaluate(double d0, double d1);

		// Token: 0x0400130C RID: 4876
		public static Function AddEval = new AddEval();

		// Token: 0x0400130D RID: 4877
		public static Function DivideEval = new DivideEval();

		// Token: 0x0400130E RID: 4878
		public static Function MultiplyEval = new MultiplyEval();

		// Token: 0x0400130F RID: 4879
		public static Function PowerEval = new PowerEval();

		// Token: 0x04001310 RID: 4880
		public static Function SubtractEval = new SubtractEval();
	}
}
