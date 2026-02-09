using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020000CC RID: 204
	public abstract class TwoOperandNumericOperation : Fixed2ArgFunction
	{
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0000F446 File Offset: 0x0000D646
		public int Type
		{
			get
			{
				throw new Exception("obsolete code should not be called");
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0000F454 File Offset: 0x0000D654
		protected double SingleOperandEvaluate(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToDouble(singleValue);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0000F470 File Offset: 0x0000D670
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

		// Token: 0x060006A7 RID: 1703
		public abstract double Evaluate(double d0, double d1);

		// Token: 0x040002ED RID: 749
		public static Function AddEval = new AddEval();

		// Token: 0x040002EE RID: 750
		public static Function DivideEval = new DivideEval();

		// Token: 0x040002EF RID: 751
		public static Function MultiplyEval = new MultiplyEval();

		// Token: 0x040002F0 RID: 752
		public static Function PowerEval = new PowerEval();

		// Token: 0x040002F1 RID: 753
		public static Function SubtractEval = new SubtractEval();
	}
}
