using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000447 RID: 1095
	public class Even : OneArg
	{
		// Token: 0x060028C9 RID: 10441 RVA: 0x000842F0 File Offset: 0x000824F0
		public override double Evaluate(double d)
		{
			if (d == 0.0)
			{
				return 0.0;
			}
			long num;
			if (d > 0.0)
			{
				num = Even.calcEven(d);
			}
			else
			{
				num = -Even.calcEven(-d);
			}
			return (double)num;
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x00084334 File Offset: 0x00082534
		private static long calcEven(double d)
		{
			long num = (long)d & -2L;
			if ((double)num == d)
			{
				return num;
			}
			return num + 2L;
		}

		// Token: 0x04001383 RID: 4995
		private const long PARITY_MASK = -2L;
	}
}
