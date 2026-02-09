using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004AA RID: 1194
	public class Sumx2py2 : XYNumericFunction
	{
		// Token: 0x06002A2E RID: 10798 RVA: 0x0008895E File Offset: 0x00086B5E
		public override Accumulator CreateAccumulator()
		{
			return Sumx2py2.XSquaredPlusYSquaredAccumulator;
		}

		// Token: 0x040013C6 RID: 5062
		private static Accumulator XSquaredPlusYSquaredAccumulator = new Sumx2py2.Accumulator3();

		// Token: 0x020004AB RID: 1195
		public class Accumulator3 : Accumulator
		{
			// Token: 0x06002A31 RID: 10801 RVA: 0x00088979 File Offset: 0x00086B79
			public double Accumulate(double x, double y)
			{
				return x * x + y * y;
			}
		}
	}
}
