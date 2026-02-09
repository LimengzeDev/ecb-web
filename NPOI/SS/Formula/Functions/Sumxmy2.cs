using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004AC RID: 1196
	public class Sumxmy2 : XYNumericFunction
	{
		// Token: 0x06002A33 RID: 10803 RVA: 0x0008898A File Offset: 0x00086B8A
		public override Accumulator CreateAccumulator()
		{
			return Sumxmy2.XMinusYSquaredAccumulator;
		}

		// Token: 0x040013C7 RID: 5063
		private static Accumulator XMinusYSquaredAccumulator = new Sumxmy2.Accumulator1();

		// Token: 0x020004AD RID: 1197
		public class Accumulator1 : Accumulator
		{
			// Token: 0x06002A36 RID: 10806 RVA: 0x000889A8 File Offset: 0x00086BA8
			public double Accumulate(double x, double y)
			{
				double num = x - y;
				return num * num;
			}
		}
	}
}
