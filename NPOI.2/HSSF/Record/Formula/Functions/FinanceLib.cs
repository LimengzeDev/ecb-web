using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000393 RID: 915
	public class FinanceLib
	{
		// Token: 0x060021B2 RID: 8626 RVA: 0x00062AC3 File Offset: 0x00060CC3
		private FinanceLib()
		{
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x00062ACC File Offset: 0x00060CCC
		public static double fv(double r, double n, double y, double p, bool t)
		{
			double result;
			if (r == 0.0)
			{
				result = -1.0 * (p + n * y);
			}
			else
			{
				double num = r + 1.0;
				result = (1.0 - Math.Pow(num, n)) * (t ? num : 1.0) * y / r - p * Math.Pow(num, n);
			}
			return result;
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x00062B40 File Offset: 0x00060D40
		public static double pv(double r, double n, double y, double f, bool t)
		{
			double result;
			if (r == 0.0)
			{
				result = -1.0 * (n * y + f);
			}
			else
			{
				double num = r + 1.0;
				result = ((1.0 - Math.Pow(num, n)) / r * (t ? num : 1.0) * y - f) / Math.Pow(num, n);
			}
			return result;
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x00062BB4 File Offset: 0x00060DB4
		public static double npv(double r, double[] cfs)
		{
			double num = 0.0;
			double num2 = r + 1.0;
			double num3 = num2;
			int i = 0;
			int num4 = cfs.Length;
			while (i < num4)
			{
				num += cfs[i] / num3;
				num3 *= num2;
				i++;
			}
			return num;
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x00062BF8 File Offset: 0x00060DF8
		public static double pmt(double r, double n, double p, double f, bool t)
		{
			double result;
			if (r == 0.0)
			{
				result = -1.0 * (f + p) / n;
			}
			else
			{
				double num = r + 1.0;
				result = (f + p * Math.Pow(num, n)) * r / ((t ? num : 1.0) * (1.0 - Math.Pow(num, n)));
			}
			return result;
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x00062C6C File Offset: 0x00060E6C
		public static double nper(double r, double y, double p, double f, bool t)
		{
			double result;
			if (r == 0.0)
			{
				result = -1.0 * (f + p) / y;
			}
			else
			{
				double num = r + 1.0;
				double num2 = (t ? num : 1.0) * y / r;
				double num3 = (num2 - f < 0.0) ? Math.Log(f - num2) : Math.Log(num2 - f);
				double num4 = (num2 - f < 0.0) ? Math.Log(-p - num2) : Math.Log(p + num2);
				double num5 = Math.Log(num);
				result = (num3 - num4) / num5;
			}
			return result;
		}
	}
}
