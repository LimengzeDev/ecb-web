using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003CD RID: 973
	public class Even : OneArg
	{
		// Token: 0x0600232E RID: 9006 RVA: 0x00067CFC File Offset: 0x00065EFC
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

		// Token: 0x0600232F RID: 9007 RVA: 0x00067D40 File Offset: 0x00065F40
		private static long calcEven(double d)
		{
			long num = (long)d & Even.PARITY_MASK;
			if ((double)num == d)
			{
				return num;
			}
			return num + 2L;
		}

		// Token: 0x04001090 RID: 4240
		private static long PARITY_MASK = -2L;
	}
}
