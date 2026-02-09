using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046D RID: 1133
	public class MathX
	{
		// Token: 0x0600295A RID: 10586 RVA: 0x0008619D File Offset: 0x0008439D
		private MathX()
		{
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000861A8 File Offset: 0x000843A8
		public static double Round(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else
			{
				if (1.7976931348623157E+308 == n)
				{
					return double.MaxValue;
				}
				if (-1.7976931348623157E+308 == n)
				{
					return 0.0;
				}
				if (p >= 0)
				{
					int value = (int)Math.Pow(10.0, (double)p);
					double num = 0.5;
					for (int i = p + 1; i > 0; i--)
					{
						num /= 10.0;
					}
					result = (double)(Math.Round((decimal)(n + num) * value) / value);
				}
				else
				{
					int value2 = (int)Math.Pow(10.0, (double)Math.Abs(p));
					result = (double)(Math.Round((decimal)n / value2) * value2);
				}
			}
			return result;
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x000862AC File Offset: 0x000844AC
		public static double RoundUp(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else
			{
				if (1.7976931348623157E+308 == n)
				{
					return double.MaxValue;
				}
				if (-1.7976931348623157E+308 == n)
				{
					double num = 1.0;
					while (p > 0)
					{
						num /= 10.0;
						p--;
					}
					return num;
				}
				if (p != 0)
				{
					double num2 = Math.Pow(10.0, (double)p);
					double num3 = Math.Abs(n * num2);
					result = (double)MathX.Sign(n) * ((num3 == (double)((long)num3)) ? (num3 / num2) : (Math.Round(num3 + 0.5) / num2));
				}
				else
				{
					double num4 = Math.Abs(n);
					result = (double)MathX.Sign(n) * ((num4 == (double)((long)num4)) ? num4 : ((double)((long)num4 + 1L)));
				}
			}
			return result;
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x00086388 File Offset: 0x00084588
		public static double RoundDown(double n, int p)
		{
			double result;
			if (double.IsNaN(n) || double.IsInfinity(n))
			{
				result = double.NaN;
			}
			else
			{
				if (1.7976931348623157E+308 == n)
				{
					return double.MaxValue;
				}
				if (-1.7976931348623157E+308 == n)
				{
					return 0.0;
				}
				if (p != 0)
				{
					double num = Math.Pow(10.0, (double)p);
					result = (double)MathX.Sign(n) * Math.Round(Math.Abs(n) * num - 0.5, MidpointRounding.AwayFromZero) / num;
				}
				else
				{
					result = (double)((long)n);
				}
			}
			return result;
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x0008641B File Offset: 0x0008461B
		public static short Sign(double d)
		{
			return (d == 0.0) ? 0 : ((d < 0.0) ? -1 : 1);
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x00086440 File Offset: 0x00084640
		public static double Average(double[] values)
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

		// Token: 0x06002960 RID: 10592 RVA: 0x00086480 File Offset: 0x00084680
		public static double Sum(double[] values)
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

		// Token: 0x06002961 RID: 10593 RVA: 0x000864B0 File Offset: 0x000846B0
		public static double Sumsq(double[] values)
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

		// Token: 0x06002962 RID: 10594 RVA: 0x000864E4 File Offset: 0x000846E4
		public static double Product(double[] values)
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

		// Token: 0x06002963 RID: 10595 RVA: 0x00086528 File Offset: 0x00084728
		public static double Min(double[] values)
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

		// Token: 0x06002964 RID: 10596 RVA: 0x0008655C File Offset: 0x0008475C
		public static double Max(double[] values)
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

		// Token: 0x06002965 RID: 10597 RVA: 0x00086590 File Offset: 0x00084790
		public static double Floor(double n, double s)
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

		// Token: 0x06002966 RID: 10598 RVA: 0x00086620 File Offset: 0x00084820
		public static double Ceiling(double n, double s)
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

		// Token: 0x06002967 RID: 10599 RVA: 0x00086698 File Offset: 0x00084898
		public static double Factorial(int n)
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

		// Token: 0x06002968 RID: 10600 RVA: 0x000866E8 File Offset: 0x000848E8
		public static double Mod(double n, double d)
		{
			double result;
			if (d == 0.0)
			{
				result = double.NaN;
			}
			else if (MathX.Sign(n) == MathX.Sign(d))
			{
				result = n % d;
			}
			else
			{
				result = (n % d + d) % d;
			}
			return result;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x00086734 File Offset: 0x00084934
		public static double Acosh(double d)
		{
			return Math.Log(Math.Sqrt(Math.Pow(d, 2.0) - 1.0) + d);
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0008675B File Offset: 0x0008495B
		public static double Asinh(double d)
		{
			return Math.Log(Math.Sqrt(d * d + 1.0) + d);
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x00086776 File Offset: 0x00084976
		public static double Atanh(double d)
		{
			return Math.Log((1.0 + d) / (1.0 - d)) / 2.0;
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000867A0 File Offset: 0x000849A0
		public static double Cosh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num + num2) / 2.0;
			return d;
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000867E0 File Offset: 0x000849E0
		public static double Sinh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num - num2) / 2.0;
			return d;
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x00086820 File Offset: 0x00084A20
		public static double Tanh(double d)
		{
			double num = Math.Pow(2.718281828459045, d);
			double num2 = Math.Pow(2.718281828459045, -d);
			d = (num - num2) / (num + num2);
			return d;
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x00086858 File Offset: 0x00084A58
		public static double SumProduct(double[][] arrays)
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

		// Token: 0x06002970 RID: 10608 RVA: 0x000868D0 File Offset: 0x00084AD0
		public static double Sumx2my2(double[] xarr, double[] yarr)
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

		// Token: 0x06002971 RID: 10609 RVA: 0x0008692C File Offset: 0x00084B2C
		public static double Sumx2py2(double[] xarr, double[] yarr)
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

		// Token: 0x06002972 RID: 10610 RVA: 0x00086988 File Offset: 0x00084B88
		public static double Sumxmy2(double[] xarr, double[] yarr)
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

		// Token: 0x06002973 RID: 10611 RVA: 0x000869E0 File Offset: 0x00084BE0
		public static double NChooseK(int n, int k)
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
				num /= MathX.Factorial(n2);
			}
			return num;
		}
	}
}
