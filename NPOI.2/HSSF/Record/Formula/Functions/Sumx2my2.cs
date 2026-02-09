using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002FB RID: 763
	public class Sumx2my2 : XYNumericFunction
	{
		// Token: 0x06001C42 RID: 7234 RVA: 0x00050793 File Offset: 0x0004E993
		protected override Accumulator CreateAccumulator()
		{
			return Sumx2my2.XSquaredMinusYSquaredAccumulator;
		}

		// Token: 0x04000D68 RID: 3432
		private static Accumulator XSquaredMinusYSquaredAccumulator = new Sumx2my2.Accumulator2();

		// Token: 0x020002FC RID: 764
		public class Accumulator2 : Accumulator
		{
			// Token: 0x06001C45 RID: 7237 RVA: 0x000507AE File Offset: 0x0004E9AE
			public double Accumulate(double x, double y)
			{
				return x * x - y * y;
			}
		}
	}
}
