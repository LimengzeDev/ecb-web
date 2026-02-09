using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003ED RID: 1005
	public abstract class NumericFunction : Function
	{
		// Token: 0x0600244E RID: 9294 RVA: 0x0006CC44 File Offset: 0x0006AE44
		public static double SingleOperandEvaluate(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			double result = OperandResolver.CoerceValueToDouble(singleValue);
			NumericFunction.CheckValue(result);
			return result;
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x0006CC68 File Offset: 0x0006AE68
		public static void CheckValue(double result)
		{
			if (double.IsNaN(result) || double.IsInfinity(result))
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x0006CC88 File Offset: 0x0006AE88
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			double num;
			try
			{
				num = this.Eval(args, srcCellRow, srcCellCol);
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x06002451 RID: 9297
		protected abstract double Eval(ValueEval[] evals, int srcCellRow, int srcCellCol);

		// Token: 0x0400111F RID: 4383
		public static double TEN = 10.0;

		// Token: 0x04001120 RID: 4384
		public static double LOG_10_TO_BASE_e = Math.Log(NumericFunction.TEN);

		// Token: 0x04001121 RID: 4385
		public static double E = 2.718281828459045;

		// Token: 0x04001122 RID: 4386
		public static double PI = 3.141592653589793;

		// Token: 0x04001123 RID: 4387
		public static double ZERO = 0.0;

		// Token: 0x04001124 RID: 4388
		public static Function ABS = new Abs();

		// Token: 0x04001125 RID: 4389
		public static Function COS = new Cos();

		// Token: 0x04001126 RID: 4390
		public static Function COSH = new Cosh();

		// Token: 0x04001127 RID: 4391
		public static Function ACOS = new Acos();

		// Token: 0x04001128 RID: 4392
		public static Function ACOSH = new Acosh();

		// Token: 0x04001129 RID: 4393
		public static Function ASIN = new Asin();

		// Token: 0x0400112A RID: 4394
		public static Function ASINH = new Asinh();

		// Token: 0x0400112B RID: 4395
		public static Function SIN = new Sin();

		// Token: 0x0400112C RID: 4396
		public static Function SINH = new Sinh();

		// Token: 0x0400112D RID: 4397
		public static Function TAN = new Tan();

		// Token: 0x0400112E RID: 4398
		public static Function TANH = new Tanh();

		// Token: 0x0400112F RID: 4399
		public static Function ATAN = new Atan();

		// Token: 0x04001130 RID: 4400
		public static Function ATANH = new Atanh();

		// Token: 0x04001131 RID: 4401
		public static Function ATAN2 = new Atan2();

		// Token: 0x04001132 RID: 4402
		public static Function DEGREES = new Degrees();

		// Token: 0x04001133 RID: 4403
		public static Function DOLLAR = new Dollar();

		// Token: 0x04001134 RID: 4404
		public static Function EXP = new Exp();

		// Token: 0x04001135 RID: 4405
		public static Function FACT = new Fact();

		// Token: 0x04001136 RID: 4406
		public static Function INT = new Int();

		// Token: 0x04001137 RID: 4407
		public static Function LN = new Ln();

		// Token: 0x04001138 RID: 4408
		public static Function LOG10 = new Log10();

		// Token: 0x04001139 RID: 4409
		public static Function RADIANS = new Radians();

		// Token: 0x0400113A RID: 4410
		public static Function SIGN = new Sign();

		// Token: 0x0400113B RID: 4411
		public static Function SQRT = new Sqrt();

		// Token: 0x0400113C RID: 4412
		public static Function CEILING = new Ceiling();

		// Token: 0x0400113D RID: 4413
		public static Function COMBIN = new Combin();

		// Token: 0x0400113E RID: 4414
		public static Function FLOOR = new Floor();

		// Token: 0x0400113F RID: 4415
		public static Function MOD = new Mod();

		// Token: 0x04001140 RID: 4416
		public static Function POWER = new Power();

		// Token: 0x04001141 RID: 4417
		public static Function ROUND = new Round();

		// Token: 0x04001142 RID: 4418
		public static Function ROUNDDOWN = new Rounddown();

		// Token: 0x04001143 RID: 4419
		public static Function ROUNDUP = new Roundup();

		// Token: 0x04001144 RID: 4420
		public static Function LOG = new Log();
	}
}
