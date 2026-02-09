using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002D RID: 45
	public abstract class OneArg : Fixed1ArgFunction
	{
		// Token: 0x0600017C RID: 380 RVA: 0x00004C18 File Offset: 0x00002E18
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

		// Token: 0x0600017D RID: 381 RVA: 0x00004C60 File Offset: 0x00002E60
		protected double Eval(ValueEval[] args, int srcCellRow, short srcCellCol)
		{
			if (args.Length != 1)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			double d = NumericFunction.SingleOperandEvaluate(args[0], srcCellRow, (int)srcCellCol);
			return this.Evaluate(d);
		}

		// Token: 0x0600017E RID: 382
		public abstract double Evaluate(double d);
	}
}
