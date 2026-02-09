using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200025A RID: 602
	public class Sumx2py2 : XYNumericFunction
	{
		// Token: 0x0600162D RID: 5677 RVA: 0x0003C40E File Offset: 0x0003A60E
		protected override Accumulator CreateAccumulator()
		{
			return Sumx2py2.XSquaredPlusYSquaredAccumulator;
		}

		// Token: 0x040009DB RID: 2523
		private static Accumulator XSquaredPlusYSquaredAccumulator = new Sumx2py2.Accumulator3();

		// Token: 0x0200025C RID: 604
		public class Accumulator3 : Accumulator
		{
			// Token: 0x06001631 RID: 5681 RVA: 0x0003C429 File Offset: 0x0003A629
			public double Accumulate(double x, double y)
			{
				return x * x + y * y;
			}
		}
	}
}
