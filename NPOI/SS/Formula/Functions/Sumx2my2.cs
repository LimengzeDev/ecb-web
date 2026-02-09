using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004A7 RID: 1191
	public class Sumx2my2 : XYNumericFunction
	{
		// Token: 0x06002A28 RID: 10792 RVA: 0x00088932 File Offset: 0x00086B32
		public override Accumulator CreateAccumulator()
		{
			return Sumx2my2.XSquaredMinusYSquaredAccumulator;
		}

		// Token: 0x040013C5 RID: 5061
		private static Accumulator XSquaredMinusYSquaredAccumulator = new Sumx2my2.Accumulator2();

		// Token: 0x020004A9 RID: 1193
		public class Accumulator2 : Accumulator
		{
			// Token: 0x06002A2C RID: 10796 RVA: 0x0008894D File Offset: 0x00086B4D
			public double Accumulate(double x, double y)
			{
				return x * x - y * y;
			}
		}
	}
}
