using System;
using NPOI.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049D RID: 1181
	public class StatsLib
	{
		// Token: 0x060029F5 RID: 10741 RVA: 0x00087B79 File Offset: 0x00085D79
		private StatsLib()
		{
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x00087B84 File Offset: 0x00085D84
		public static double avedev(double[] v)
		{
			double num = 0.0;
			int i = 0;
			int num2 = v.Length;
			while (i < num2)
			{
				num += v[i];
				i++;
			}
			double num3 = num / (double)v.Length;
			num = 0.0;
			int j = 0;
			int num4 = v.Length;
			while (j < num4)
			{
				num += Math.Abs(v[j] - num3);
				j++;
			}
			return num / (double)v.Length;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x00087C04 File Offset: 0x00085E04
		public static double stdev(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				result = Math.Sqrt(StatsLib.devsq(v) / (double)(v.Length - 1));
			}
			return result;
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x00087C38 File Offset: 0x00085E38
		public static double var(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				result = StatsLib.devsq(v) / (double)(v.Length - 1);
			}
			return result;
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x00087C68 File Offset: 0x00085E68
		public static double varp(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				result = StatsLib.devsq(v) / (double)v.Length;
			}
			return result;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x00087C98 File Offset: 0x00085E98
		public static double mode(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				int[] array = new int[v.Length];
				Arrays.Fill<int>(array, 1);
				int i = 0;
				int num = v.Length;
				while (i < num)
				{
					int j = i + 1;
					int num2 = v.Length;
					while (j < num2)
					{
						if (v[i] == v[j])
						{
							array[i]++;
						}
						j++;
					}
					i++;
				}
				double num3 = 0.0;
				int num4 = 0;
				int k = 0;
				int num5 = array.Length;
				while (k < num5)
				{
					if (array[k] > num4)
					{
						num3 = v[k];
						num4 = array[k];
					}
					k++;
				}
				result = ((num4 > 1) ? num3 : double.NaN);
			}
			return result;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x00087D60 File Offset: 0x00085F60
		public static double median(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length >= 1)
			{
				int num = v.Length;
				Array.Sort<double>(v);
				result = ((num % 2 == 0) ? ((v[num / 2] + v[num / 2 - 1]) / 2.0) : v[num / 2]);
			}
			return result;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x00087DB0 File Offset: 0x00085FB0
		public static double devsq(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length >= 1)
			{
				double num = 0.0;
				int num2 = v.Length;
				for (int i = 0; i < num2; i++)
				{
					num += v[i];
				}
				double num3 = num / (double)num2;
				num = 0.0;
				for (int j = 0; j < num2; j++)
				{
					num += (v[j] - num3) * (v[j] - num3);
				}
				result = ((num2 == 1) ? 0.0 : num);
			}
			return result;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x00087E40 File Offset: 0x00086040
		public static double kthLargest(double[] v, int k)
		{
			double result = double.NaN;
			k--;
			if (v != null && v.Length > k && k >= 0)
			{
				Array.Sort<double>(v);
				result = v[v.Length - k - 1];
			}
			return result;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x00087E7C File Offset: 0x0008607C
		public static double kthSmallest(double[] v, int k)
		{
			double result = double.NaN;
			k--;
			if (v != null && v.Length > k && k >= 0)
			{
				Array.Sort<double>(v);
				result = v[k];
			}
			return result;
		}
	}
}
