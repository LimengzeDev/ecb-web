using System;
using System.Collections.Generic;

namespace VRK
{
	// Token: 0x02000003 RID: 3
	public static class Statistics
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000021B8 File Offset: 0x000003B8
		public static double Mean(IEnumerable<double> values)
		{
			double num = 0.0;
			int num2 = 0;
			foreach (double num3 in values)
			{
				double num4 = num3;
				num += num4;
				num2++;
			}
			return num / (double)num2;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000222C File Offset: 0x0000042C
		public static double StdDev(IEnumerable<double> values, out double mean)
		{
			mean = Statistics.Mean(values);
			double num = 0.0;
			int num2 = 0;
			foreach (double num3 in values)
			{
				double num4 = num3;
				double num5 = num4 - mean;
				num += num5 * num5;
				num2++;
			}
			return Math.Sqrt(num / (double)num2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000022B8 File Offset: 0x000004B8
		public static double StdDev(IEnumerable<double> values)
		{
			double num;
			return Statistics.StdDev(values, out num);
		}
	}
}
