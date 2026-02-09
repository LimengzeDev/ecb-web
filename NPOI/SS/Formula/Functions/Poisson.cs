using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000486 RID: 1158
	public class Poisson : Fixed3ArgFunction
	{
		// Token: 0x060029AF RID: 10671 RVA: 0x000871AE File Offset: 0x000853AE
		private bool IsDefaultResult(double x, double mean)
		{
			return x == 0.0 && mean == 0.0;
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x000871CB File Offset: 0x000853CB
		private bool CheckArgument(double aDouble)
		{
			NumericFunction.CheckValue(aDouble);
			if (aDouble < 0.0)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			return true;
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x000871EB File Offset: 0x000853EB
		private double probability(int k, double lambda)
		{
			return Math.Pow(lambda, (double)k) * Math.Exp(-lambda) / (double)this.Factorial(k);
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x00087208 File Offset: 0x00085408
		private double cumulativeProbability(int x, double lambda)
		{
			double num = 0.0;
			for (int i = 0; i <= x; i++)
			{
				num += this.probability(i, lambda);
			}
			return num;
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x00087237 File Offset: 0x00085437
		public long Factorial(int n)
		{
			if (n < 0 || n > 20)
			{
				throw new ArgumentException("Valid argument should be in the range [0..20]");
			}
			return this.FACTORIALS[n];
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x00087258 File Offset: 0x00085458
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			bool booleanValue = ((BoolEval)arg2).BooleanValue;
			double num = 0.0;
			try
			{
				double num2 = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num3 = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				if (this.IsDefaultResult(num2, num3))
				{
					return new NumberEval(1.0);
				}
				this.CheckArgument(num2);
				this.CheckArgument(num3);
				if (booleanValue)
				{
					num = this.cumulativeProbability((int)num2, num3);
				}
				else
				{
					num = this.probability((int)num2, num3);
				}
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x040013AB RID: 5035
		private const double DEFAULT_RETURN_RESULT = 1.0;

		// Token: 0x040013AC RID: 5036
		private long[] FACTORIALS = new long[]
		{
			1L,
			1L,
			2L,
			6L,
			24L,
			120L,
			720L,
			5040L,
			40320L,
			362880L,
			3628800L,
			39916800L,
			479001600L,
			6227020800L,
			87178291200L,
			1307674368000L,
			20922789888000L,
			355687428096000L,
			6402373705728000L,
			121645100408832000L,
			2432902008176640000L
		};
	}
}
