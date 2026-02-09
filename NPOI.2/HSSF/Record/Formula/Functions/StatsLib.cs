using System;
using NPOI.Util;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001AB RID: 427
	public class StatsLib
	{
		// Token: 0x06001075 RID: 4213 RVA: 0x0002BC7B File Offset: 0x00029E7B
		private StatsLib()
		{
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0002BC84 File Offset: 0x00029E84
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

		// Token: 0x06001077 RID: 4215 RVA: 0x0002BD04 File Offset: 0x00029F04
		public static double stdev(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				result = Math.Sqrt(StatsLib.devsq(v) / (double)(v.Length - 1));
			}
			return result;
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0002BD38 File Offset: 0x00029F38
		public static double mode(double[] v)
		{
			double result = double.NaN;
			if (v != null && v.Length > 1)
			{
				int[] array = new int[v.Length];
				Arrays.Fill(array, 1);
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

		// Token: 0x06001079 RID: 4217 RVA: 0x0002BE00 File Offset: 0x0002A000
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

		// Token: 0x0600107A RID: 4218 RVA: 0x0002BE50 File Offset: 0x0002A050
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

		// Token: 0x0600107B RID: 4219 RVA: 0x0002BEE0 File Offset: 0x0002A0E0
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

		// Token: 0x0600107C RID: 4220 RVA: 0x0002BF1C File Offset: 0x0002A11C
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
