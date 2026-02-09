using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003C8 RID: 968
	public class Sumxmy2 : XYNumericFunction
	{
		// Token: 0x06002323 RID: 8995 RVA: 0x00067C77 File Offset: 0x00065E77
		protected override Accumulator CreateAccumulator()
		{
			return Sumxmy2.XMinusYSquaredAccumulator;
		}

		// Token: 0x0400108F RID: 4239
		private static Accumulator XMinusYSquaredAccumulator = new Sumxmy2.Accumulator1();

		// Token: 0x020003C9 RID: 969
		public class Accumulator1 : Accumulator
		{
			// Token: 0x06002326 RID: 8998 RVA: 0x00067C94 File Offset: 0x00065E94
			public double Accumulate(double x, double y)
			{
				double num = x - y;
				return num * num;
			}
		}
	}
}
