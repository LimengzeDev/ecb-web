using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035B RID: 859
	public class MathX
	{
		// Token: 0x06002005 RID: 8197 RVA: 0x0005CF34 File Offset: 0x0005B134
		private MathX()
		{
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x0005CF3C File Offset: 0x0005B13C
		public static double round(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else if (p != 0)
			{
				double num = Math.Pow(10.0, (double)p);
				result = Math.Round(n * num) / num;
			}
			else
			{
				result = Math.Round(n);
			}
			return result;
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0005CF90 File Offset: 0x0005B190
		public static double roundUp(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else if (p != 0)
			{
				double num = Math.Pow(10.0, (double)p);
				double num2 = Math.Abs(n * num);
				result = (double)MathX.sign(n) * ((num2 == (double)((long)num2)) ? (num2 / num) : (Math.Round(num2 + 0.5) / num));
			}
			else
			{
				double num3 = Math.Abs(n);
				result = (double)MathX.sign(n) * ((num3 == (double)((long)num3)) ? num3 : ((double)((long)num3 + 1L)));
			}
			return result;
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0005D020 File Offset: 0x0005B220
		public static double roundDown(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else if (p != 0)
			{
				double num = Math.Pow(10.0, (double)p);
				result = (double)MathX.sign(n) * Math.Round(Math.Abs(n) * num - 0.5) / num;
			}
			else
			{
				result = (double)((long)n);
			}
			return result;
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0005D086 File Offset: 0x0005B286
		public static short sign(double d)
		{
			return (d == 0.0) ? 0 : ((d < 0.0) ? -1 : 1);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0005D0A8 File Offset: 0x0005B2A8
		public static double average(double[] values)
		{
			double num = 0.0;
			int i = 0;
			int num2 = values.Length;
			while (i < num2)
			{
				num += values[i];
				i++;
			}
			return num / (double)values.Length;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x0005D0E8 File Offset: 0x0005B2E8
		public static double sum(double[] values)
		{
			double num = 0.0;
			int i = 0;
			int num2 = values.Length;
			while (i < num2)
			{
				num += values[i];
				i++;
			}
			return num;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0005D118 File Offset: 0x0005B318
		public static double sumsq(double[] values)
		{
			double num = 0.0;
			int i = 0;
			int num2 = values.Length;
			while (i < num2)
			{
				num += values[i] * values[i];
				i++;
			}
			return num;
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0005D14C File Offset: 0x0005B34C
		public static double product(double[] values)
		{
			double num = 0.0;
			if (values != null && values.Length > 0)
			{
				num = 1.0;
				int i = 0;
				int num2 = values.Length;
				while (i < num2)
				{
					num *= values[i];
					i++;
				}
			}
			return num;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0005D190 File Offset: 0x0005B390
		public static double min(double[] values)
		{
			double num = double.PositiveInfinity;
			int i = 0;
			int num2 = values.Length;
			while (i < num2)
			{
				num = Math.Min(num, values[i]);
				i++;
			}
			return num;
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0005D1C4 File Offset: 0x0005B3C4
		public static double max(double[] values)
		{
			double num = double.NegativeInfinity;
			int i = 0;
			int num2 = values.Length;
			while (i < num2)
			{
				num = Math.Max(num, values[i]);
				i++;
			}
			return num;
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0005D1F8 File Offset: 0x0005B3F8
		public static double floor(double n, double s)
		{
			double result;
			if ((n < 0.0 && s > 0.0) || (n > 0.0 && s < 0.0) || (s == 0.0 && n != 0.0))
			{
				result = double.NaN;
			}
			else
			{
				result = ((n == 0.0 || s == 0.0) ? 0.0 : (Math.Floor(n / s) * s));
			}
			return result;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0005D288 File Offset: 0x0005B488
		public static double ceiling(double n, double s)
		{
			double result;
			if ((n < 0.0 && s > 0.0) || (n > 0.0 && s < 0.0))
			{
				result = double.NaN;
			}
			else
			{
				result = ((n == 0.0 || s == 0.0) ? 0.0 : (Math.Ceiling(n / s) * s));
			}
			return result;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0005D300 File Offset: 0x0005B500
		public static double factorial(int n)
		{
			double num = 1.0;
			if (n >= 0)
			{
				if (n <= 170)
				{
					for (int i = 1; i <= n; i++)
					{
						num *= (double)i;
					}
				}
				else
				{
					num = double.PositiveInfinity;
				}
			}
			else
			{
				num = double.NaN;
			}
			return num;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0005D350 File Offset: 0x0005B550
		public static double mod(double n, double d)
		{
			double result;
			if (d == 0.0)
			{
				result = double.NaN;
			}
			else if (MathX.sign(n) == MathX.sign(d))
			{
				double num = Math.Abs(n / d);
				num -= (double)((long)num);
				result = (double)MathX.sign(d) * Math.Abs(num * d);
			}
			else
			{
				double num2 = Math.Abs(n / d);
				num2 -= (double)((long)num2);
				num2 = Math.Ceiling(num2) - num2;
				result = (double)MathX.sign(d) * Math.Abs(num2 * d);
			}
			return result;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0005D3D9 File Offset: 0x0005B5D9
		public static double acosh(double d)
		{
			return Math.Log(Math.Sqrt(Math.Pow(d, 2.0) - 1.0) + d);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0005D400 File Offset: 0x0005B600
		public static double asinh(double d)
		{
			return Math.Log(Math.Sqrt(d * d + 1.0) + d);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0005D41B File Offset: 0x0005B61B
		public static double atanh(double d)
		{
			return Math.Log((1.0 + d) / (1.0 - d)) / 2.0;
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0005D444 File Offset: 0x0005B644
		public static double cosh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num + num2) / 2.0;
			return d;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x0005D484 File Offset: 0x0005B684
		public static double sinh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num - num2) / 2.0;
			return d;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x0005D4C4 File Offset: 0x0005B6C4
		public static double tanh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num - num2) / (num + num2);
			return d;
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0005D4FC File Offset: 0x0005B6FC
		public static double sumproduct(double[][] arrays)
		{
			double num = 0.0;
			try
			{
				int num2 = arrays.Length;
				int num3 = arrays[0].Length;
				for (int i = 0; i < num3; i++)
				{
					double num4 = 1.0;
					for (int j = 0; j < num2; j++)
					{
						num4 *= arrays[j][i];
					}
					num += num4;
				}
			}
			catch (IndexOutOfRangeException)
			{
				num = double.NaN;
			}
			return num;
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x0005D574 File Offset: 0x0005B774
		public static double sumx2my2(double[] xarr, double[] yarr)
		{
			double num = 0.0;
			try
			{
				int i = 0;
				int num2 = xarr.Length;
				while (i < num2)
				{
					num += (xarr[i] + yarr[i]) * (xarr[i] - yarr[i]);
					i++;
				}
			}
			catch (IndexOutOfRangeException)
			{
				num = double.NaN;
			}
			return num;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0005D5D0 File Offset: 0x0005B7D0
		public static double sumx2py2(double[] xarr, double[] yarr)
		{
			double num = 0.0;
			try
			{
				int i = 0;
				int num2 = xarr.Length;
				while (i < num2)
				{
					num += xarr[i] * xarr[i] + yarr[i] * yarr[i];
					i++;
				}
			}
			catch (IndexOutOfRangeException)
			{
				num = double.NaN;
			}
			return num;
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x0005D62C File Offset: 0x0005B82C
		public static double sumxmy2(double[] xarr, double[] yarr)
		{
			double num = 0.0;
			try
			{
				int i = 0;
				int num2 = xarr.Length;
				while (i < num2)
				{
					double num3 = xarr[i] - yarr[i];
					num += num3 * num3;
					i++;
				}
			}
			catch (IndexOutOfRangeException)
			{
				num = double.NaN;
			}
			return num;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x0005D684 File Offset: 0x0005B884
		public static double nChooseK(int n, int k)
		{
			double num = 1.0;
			if (n < 0 || k < 0 || n < k)
			{
				num = double.NaN;
			}
			else
			{
				int n2 = Math.Min(n - k, k);
				int num2 = Math.Max(n - k, k);
				for (int i = num2; i < n; i++)
				{
					num *= (double)(i + 1);
				}
				num /= MathX.factorial(n2);
			}
			return num;
		}
	}
}
