using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200044B RID: 1099
	public abstract class FinanceFunction : Function3Arg, Function4Arg, Function
	{
		// Token: 0x060028D2 RID: 10450 RVA: 0x0008438D File Offset: 0x0008258D
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, FinanceFunction.DEFAULT_ARG3);
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x000843A1 File Offset: 0x000825A1
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, arg3, FinanceFunction.DEFAULT_ARG4);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x000843B8 File Offset: 0x000825B8
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3, ValueEval arg4)
		{
			double num2;
			try
			{
				double rate = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double arg5 = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double arg6 = NumericFunction.SingleOperandEvaluate(arg2, srcRowIndex, srcColumnIndex);
				double arg7 = NumericFunction.SingleOperandEvaluate(arg3, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg4, srcRowIndex, srcColumnIndex);
				num2 = this.Evaluate(rate, arg5, arg6, arg7, num != 0.0);
				NumericFunction.CheckValue(num2);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num2);
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x00084444 File Offset: 0x00082644
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 3:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], FinanceFunction.DEFAULT_ARG3, FinanceFunction.DEFAULT_ARG4);
			case 4:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], args[3], FinanceFunction.DEFAULT_ARG4);
			case 5:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2], args[3], args[4]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000844C0 File Offset: 0x000826C0
		public double Evaluate(double[] ds)
		{
			double arg = 0.0;
			double num = 0.0;
			switch (ds.Length)
			{
			case 3:
				break;
			case 4:
				arg = ds[3];
				break;
			case 5:
				num = ds[4];
				break;
			default:
				throw new ArgumentException("Wrong number of arguments");
			}
			return this.Evaluate(ds[0], ds[1], ds[2], arg, num != 0.0);
		}

		// Token: 0x060028D7 RID: 10455
		public abstract double Evaluate(double rate, double arg1, double arg2, double arg3, bool type);

		// Token: 0x04001384 RID: 4996
		private static ValueEval DEFAULT_ARG3 = NumberEval.ZERO;

		// Token: 0x04001385 RID: 4997
		private static ValueEval DEFAULT_ARG4 = BoolEval.FALSE;

		// Token: 0x04001386 RID: 4998
		public static readonly Function FV = new Fv();

		// Token: 0x04001387 RID: 4999
		public static readonly Function NPER = new Nper();

		// Token: 0x04001388 RID: 5000
		public static readonly Function PMT = new Pmt();

		// Token: 0x04001389 RID: 5001
		public static readonly Function PV = new Pv();
	}
}
