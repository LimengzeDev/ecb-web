using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200040D RID: 1037
	public abstract class AggregateFunction : MultiOperandNumericFunction
	{
		// Token: 0x06002817 RID: 10263 RVA: 0x000825F0 File Offset: 0x000807F0
		public static Function SubtotalInstance(Function func)
		{
			AggregateFunction func2 = (AggregateFunction)func;
			return new SubtotalInstance(func2);
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x0008260A File Offset: 0x0008080A
		protected AggregateFunction() : base(false, false)
		{
		}

		// Token: 0x04001345 RID: 4933
		public static readonly Function AVEDEV = new AVEDEV();

		// Token: 0x04001346 RID: 4934
		public static readonly Function AVERAGE = new AVERAGE();

		// Token: 0x04001347 RID: 4935
		public static readonly Function DEVSQ = new DEVSQ();

		// Token: 0x04001348 RID: 4936
		public static readonly Function LARGE = new LARGE();

		// Token: 0x04001349 RID: 4937
		public static readonly Function MAX = new MAX();

		// Token: 0x0400134A RID: 4938
		public static readonly Function MEDIAN = new MEDIAN();

		// Token: 0x0400134B RID: 4939
		public static readonly Function MIN = new MIN();

		// Token: 0x0400134C RID: 4940
		public static readonly Function PRODUCT = new PRODUCT();

		// Token: 0x0400134D RID: 4941
		public static readonly Function SMALL = new SMALL();

		// Token: 0x0400134E RID: 4942
		public static readonly Function STDEV = new STDEV();

		// Token: 0x0400134F RID: 4943
		public static readonly Function SUM = new SUM();

		// Token: 0x04001350 RID: 4944
		public static readonly Function SUMSQ = new SUMSQ();

		// Token: 0x04001351 RID: 4945
		public static readonly Function VAR = new VAR();

		// Token: 0x04001352 RID: 4946
		public static readonly Function VARP = new VARP();

		// Token: 0x04001353 RID: 4947
		public static readonly Function PERCENTILE = new Percentile();

		// Token: 0x0200040E RID: 1038
		internal class ValueCollector : MultiOperandNumericFunction
		{
			// Token: 0x0600281A RID: 10266 RVA: 0x000826B7 File Offset: 0x000808B7
			public ValueCollector() : base(false, false)
			{
			}

			// Token: 0x0600281B RID: 10267 RVA: 0x000826C1 File Offset: 0x000808C1
			public static double[] CollectValues(params ValueEval[] operands)
			{
				return AggregateFunction.ValueCollector.instance.GetNumberArray(operands);
			}

			// Token: 0x0600281C RID: 10268 RVA: 0x000826CE File Offset: 0x000808CE
			protected internal override double Evaluate(double[] values)
			{
				throw new InvalidOperationException("should not be called");
			}

			// Token: 0x04001354 RID: 4948
			private static AggregateFunction.ValueCollector instance = new AggregateFunction.ValueCollector();
		}
	}
}
