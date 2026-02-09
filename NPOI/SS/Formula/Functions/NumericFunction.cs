using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AE RID: 174
	public abstract class NumericFunction : Function
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x0000F490 File Offset: 0x0000D690
		public static double SingleOperandEvaluate(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			double result = OperandResolver.CoerceValueToDouble(singleValue);
			NumericFunction.CheckValue(result);
			return result;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		public static void CheckValue(double result)
		{
			if (double.IsNaN(result) || double.IsInfinity(result))
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000F4D4 File Offset: 0x0000D6D4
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

		// Token: 0x060003F3 RID: 1011
		protected abstract double Eval(ValueEval[] evals, int srcCellRow, int srcCellCol);

		// Token: 0x0400032C RID: 812
		public const double TEN = 10.0;

		// Token: 0x0400032D RID: 813
		public const double E = 2.718281828459045;

		// Token: 0x0400032E RID: 814
		public const double PI = 3.141592653589793;

		// Token: 0x0400032F RID: 815
		public const double ZERO = 0.0;

		// Token: 0x04000330 RID: 816
		public static readonly double LOG_10_TO_BASE_e = Math.Log(10.0);

		// Token: 0x04000331 RID: 817
		public static readonly Function ABS = new Abs();

		// Token: 0x04000332 RID: 818
		public static readonly Function COS = new Cos();

		// Token: 0x04000333 RID: 819
		public static readonly Function COSH = new Cosh();

		// Token: 0x04000334 RID: 820
		public static readonly Function ACOS = new Acos();

		// Token: 0x04000335 RID: 821
		public static readonly Function ACOSH = new Acosh();

		// Token: 0x04000336 RID: 822
		public static readonly Function ASIN = new Asin();

		// Token: 0x04000337 RID: 823
		public static readonly Function ASINH = new Asinh();

		// Token: 0x04000338 RID: 824
		public static readonly Function SIN = new Sin();

		// Token: 0x04000339 RID: 825
		public static readonly Function SINH = new Sinh();

		// Token: 0x0400033A RID: 826
		public static readonly Function TAN = new Tan();

		// Token: 0x0400033B RID: 827
		public static readonly Function TANH = new Tanh();

		// Token: 0x0400033C RID: 828
		public static readonly Function ATAN = new Atan();

		// Token: 0x0400033D RID: 829
		public static readonly Function ATANH = new Atanh();

		// Token: 0x0400033E RID: 830
		public static readonly Function ATAN2 = new Atan2();

		// Token: 0x0400033F RID: 831
		public static readonly Function DEGREES = new Degrees();

		// Token: 0x04000340 RID: 832
		public static readonly Function DOLLAR = new Dollar();

		// Token: 0x04000341 RID: 833
		public static readonly Function EXP = new Exp();

		// Token: 0x04000342 RID: 834
		public static readonly Function FACT = new Fact();

		// Token: 0x04000343 RID: 835
		public static readonly Function INT = new Int();

		// Token: 0x04000344 RID: 836
		public static readonly Function LN = new Ln();

		// Token: 0x04000345 RID: 837
		public static readonly Function LOG10 = new Log10();

		// Token: 0x04000346 RID: 838
		public static readonly Function RADIANS = new Radians();

		// Token: 0x04000347 RID: 839
		public static readonly Function SIGN = new Sign();

		// Token: 0x04000348 RID: 840
		public static readonly Function SQRT = new Sqrt();

		// Token: 0x04000349 RID: 841
		public static readonly Function CEILING = new Ceiling();

		// Token: 0x0400034A RID: 842
		public static readonly Function COMBIN = new Combin();

		// Token: 0x0400034B RID: 843
		public static readonly Function FLOOR = new Floor();

		// Token: 0x0400034C RID: 844
		public static readonly Function MOD = new Mod();

		// Token: 0x0400034D RID: 845
		public static readonly Function POWER = new Power();

		// Token: 0x0400034E RID: 846
		public static readonly Function ROUND = new Round();

		// Token: 0x0400034F RID: 847
		public static readonly Function ROUNDDOWN = new Rounddown();

		// Token: 0x04000350 RID: 848
		public static readonly Function ROUNDUP = new Roundup();

		// Token: 0x04000351 RID: 849
		public static readonly Function LOG = new Log();

		// Token: 0x04000352 RID: 850
		public static readonly Function TRUNC = new Trunc();

		// Token: 0x04000353 RID: 851
		public static readonly Function POISSON = new Poisson();
	}
}
