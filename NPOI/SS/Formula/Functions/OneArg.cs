using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000444 RID: 1092
	public abstract class OneArg : Fixed1ArgFunction
	{
		// Token: 0x060028C2 RID: 10434 RVA: 0x0008424C File Offset: 0x0008244C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double num;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				num = this.Evaluate(d);
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x00084294 File Offset: 0x00082494
		protected double Eval(ValueEval[] args, int srcCellRow, short srcCellCol)
		{
			if (args.Length != 1)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			double d = NumericFunction.SingleOperandEvaluate(args[0], srcCellRow, (int)srcCellCol);
			return this.Evaluate(d);
		}

		// Token: 0x060028C4 RID: 10436
		public abstract double Evaluate(double d);
	}
}
