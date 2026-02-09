using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000491 RID: 1169
	public class Odd : OneArg
	{
		// Token: 0x060029CC RID: 10700 RVA: 0x00087534 File Offset: 0x00085734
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

		// Token: 0x060029CD RID: 10701 RVA: 0x00087578 File Offset: 0x00085778
		private static long CalcOdd(double d)
		{
			double num = d + 1.0;
			long num2 = (long)num & -2L;
			if ((double)num2 == num)
			{
				return num2 - 1L;
			}
			return num2 + 1L;
		}

		// Token: 0x040013AE RID: 5038
		private const long PARITY_MASK = -2L;
	}
}
