using System;

namespace OA.Common
{
	// Token: 0x02000019 RID: 25
	public class DataConverter
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002B1B File Offset: 0x00000D1B
		protected DataConverter()
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002B24 File Offset: 0x00000D24
		public static bool CBoolean(string input)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(input))
			{
				return flag;
			}
			input = input.Trim();
			return string.Compare(input, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "yes", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "1", StringComparison.OrdinalIgnoreCase) == 0 || flag;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002B72 File Offset: 0x00000D72
		public static DateTime CDate(object input)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDate(input.ToString());
			}
			return DateTime.Now;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B98 File Offset: 0x00000D98
		public static DateTime CDate(string input)
		{
			DateTime now;
			if (!DateTime.TryParse(input, out now))
			{
				now = DateTime.Now;
			}
			return now;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002BB8 File Offset: 0x00000DB8
		public static DateTime? CDate(string input, DateTime? outTime)
		{
			DateTime value;
			if (!DateTime.TryParse(input, out value))
			{
				return outTime;
			}
			return new DateTime?(value);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public static string CDateString(string input)
		{
			DateTime dateTime;
			if (!DateTime.TryParse(input, out dateTime))
			{
				return string.Empty;
			}
			return dateTime.ToString("yyyy-MM-dd");
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002C01 File Offset: 0x00000E01
		public static decimal CDecimal(object input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002C0F File Offset: 0x00000E0F
		public static decimal CDecimal(string input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002C1D File Offset: 0x00000E1D
		public static decimal CDecimal(object input, decimal defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDecimal(input.ToString(), defaultValue);
			}
			return 0m;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002C44 File Offset: 0x00000E44
		public static decimal CDecimal(string input, decimal defaultValue)
		{
			decimal result;
			if (!decimal.TryParse(input, out result))
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C5E File Offset: 0x00000E5E
		public static double CDouble(object input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002C6F File Offset: 0x00000E6F
		public static double CDouble(string input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C80 File Offset: 0x00000E80
		public static double CDouble(object input, double defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CDouble(input.ToString(), defaultValue);
			}
			return 0.0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002CAC File Offset: 0x00000EAC
		public static double CDouble(string input, double defaultValue)
		{
			double result;
			if (!double.TryParse(input, out result))
			{
				return defaultValue;
			}
			return result;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002CC6 File Offset: 0x00000EC6
		public static int CLng(object input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002CCF File Offset: 0x00000ECF
		public static int CLng(string input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public static int CLng(object input, int defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CLng(input.ToString(), defaultValue);
			}
			return defaultValue;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002CFC File Offset: 0x00000EFC
		public static int CLng(string input, int defaultValue)
		{
			int result;
			if (!int.TryParse(input, out result))
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D16 File Offset: 0x00000F16
		public static float CSingle(object input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002D23 File Offset: 0x00000F23
		public static float CSingle(string input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002D30 File Offset: 0x00000F30
		public static float CSingle(object input, float defaultValue)
		{
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				return DataConverter.CSingle(input.ToString(), defaultValue);
			}
			return 0f;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002D58 File Offset: 0x00000F58
		public static float CSingle(string input, float defaultValue)
		{
			float result;
			if (!float.TryParse(input, out result))
			{
				result = defaultValue;
			}
			return result;
		}
	}
}
