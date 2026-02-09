using System;
using System.Collections.Generic;
using NPOI.SS.Formula.Eval;
using NPOI.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A6 RID: 166
	public class FactDouble : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x060003C8 RID: 968 RVA: 0x0000EBCC File Offset: 0x0000CDCC
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE)
		{
			int num;
			try
			{
				num = OperandResolver.CoerceValueToInt(numberVE);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num < 0)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval((double)FactDouble.factorial(num).LongValue());
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000EC18 File Offset: 0x0000CE18
		public static BigInteger factorial(int n)
		{
			if (n == 0 || n < 0)
			{
				return BigInteger.One;
			}
			if (FactDouble.cache.ContainsKey(n))
			{
				return FactDouble.cache[n];
			}
			BigInteger bigInteger = BigInteger.ValueOf((long)n).Multiply(FactDouble.factorial(n - 2));
			FactDouble.cache.Add(n, bigInteger);
			return bigInteger;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000EC6D File Offset: 0x0000CE6D
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x0400031A RID: 794
		public static FreeRefFunction instance = new FactDouble();

		// Token: 0x0400031B RID: 795
		private static Dictionary<int, BigInteger> cache = new Dictionary<int, BigInteger>();
	}
}
