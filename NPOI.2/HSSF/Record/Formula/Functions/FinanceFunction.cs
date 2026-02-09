using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000177 RID: 375
	public abstract class FinanceFunction : Function3Arg, Function4Arg, Function
	{
		// Token: 0x06000E08 RID: 3592 RVA: 0x000232AC File Offset: 0x000214AC
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, FinanceFunction.DEFAULT_ARG3);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x000232C0 File Offset: 0x000214C0
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1, arg2, arg3, FinanceFunction.DEFAULT_ARG4);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x000232D8 File Offset: 0x000214D8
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

		// Token: 0x06000E0B RID: 3595 RVA: 0x00023364 File Offset: 0x00021564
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

		// Token: 0x06000E0C RID: 3596 RVA: 0x000233E0 File Offset: 0x000215E0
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

		// Token: 0x06000E0D RID: 3597
		public abstract double Evaluate(double rate, double arg1, double arg2, double arg3, bool type);

		// Token: 0x04000557 RID: 1367
		private static ValueEval DEFAULT_ARG3 = NumberEval.ZERO;

		// Token: 0x04000558 RID: 1368
		private static ValueEval DEFAULT_ARG4 = BoolEval.FALSE;

		// Token: 0x04000559 RID: 1369
		public static Function FV = new Fv();

		// Token: 0x0400055A RID: 1370
		public static Function NPER = new Nper();

		// Token: 0x0400055B RID: 1371
		public static Function PMT = new Pmt();

		// Token: 0x0400055C RID: 1372
		public static Function PV = new Pv();
	}
}
