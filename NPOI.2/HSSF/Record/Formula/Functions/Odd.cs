using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C4 RID: 196
	public class Odd : OneArg
	{
		// Token: 0x06000686 RID: 1670 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public override double Evaluate(double d)
		{
			if (d == 0.0)
			{
				return 1.0;
			}
			long num;
			if (d > 0.0)
			{
				num = Odd.CalcOdd(d);
			}
			else
			{
				num = -Odd.CalcOdd(-d);
			}
			return (double)num;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0000ED34 File Offset: 0x0000CF34
		private static long CalcOdd(double d)
		{
			double num = d + 1.0;
			long num2 = (long)num & Odd.PARITY_MASK;
			if ((double)num2 == num)
			{
				return num2 - 1L;
			}
			return num2 + 1L;
		}

		// Token: 0x040002D4 RID: 724
		private static long PARITY_MASK = -2L;
	}
}
