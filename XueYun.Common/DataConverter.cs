using System;

namespace XueYun.Common
{
	// Token: 0x02000015 RID: 21
	public class DataConverter
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002452 File Offset: 0x00000652
		protected DataConverter()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002460 File Offset: 0x00000660
		public static bool CBoolean(string input)
		{
			bool flag = false;
			bool result;
			if (string.IsNullOrEmpty(input))
			{
				result = flag;
			}
			else
			{
				input = input.Trim();
				result = (string.Compare(input, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "yes", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(input, "1", StringComparison.OrdinalIgnoreCase) == 0 || flag);
			}
			return result;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024C8 File Offset: 0x000006C8
		public static DateTime CDate(object input)
		{
			DateTime result;
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				result = DataConverter.CDate(input.ToString());
			}
			else
			{
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002508 File Offset: 0x00000708
		public static DateTime CDate(string input)
		{
			DateTime now;
			if (!DateTime.TryParse(input, out now))
			{
				now = DateTime.Now;
			}
			return now;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002530 File Offset: 0x00000730
		public static DateTime? CDate(string input, DateTime? outTime)
		{
			DateTime value;
			DateTime? result;
			if (!DateTime.TryParse(input, out value))
			{
				result = outTime;
			}
			else
			{
				result = new DateTime?(value);
			}
			return result;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000255C File Offset: 0x0000075C
		public static string CDateString(string input)
		{
			DateTime dateTime;
			string result;
			if (!DateTime.TryParse(input, out dateTime))
			{
				result = string.Empty;
			}
			else
			{
				result = dateTime.ToString("yyyy-MM-dd");
			}
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002590 File Offset: 0x00000790
		public static decimal CDecimal(object input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025B0 File Offset: 0x000007B0
		public static decimal CDecimal(string input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000025D0 File Offset: 0x000007D0
		public static decimal CDecimal(object input, decimal defaultValue)
		{
			decimal result;
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				result = DataConverter.CDecimal(input.ToString(), defaultValue);
			}
			else
			{
				result = 0m;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002610 File Offset: 0x00000810
		public static decimal CDecimal(string input, decimal defaultValue)
		{
			decimal result;
			if (!decimal.TryParse(input, out result))
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002634 File Offset: 0x00000834
		public static double CDouble(object input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002658 File Offset: 0x00000858
		public static double CDouble(string input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000267C File Offset: 0x0000087C
		public static double CDouble(object input, double defaultValue)
		{
			double result;
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				result = DataConverter.CDouble(input.ToString(), defaultValue);
			}
			else
			{
				result = 0.0;
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000026C0 File Offset: 0x000008C0
		public static double CDouble(string input, double defaultValue)
		{
			double num;
			double result;
			if (!double.TryParse(input, out num))
			{
				result = defaultValue;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026E4 File Offset: 0x000008E4
		public static int CLng(object input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002700 File Offset: 0x00000900
		public static int CLng(string input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000271C File Offset: 0x0000091C
		public static int CLng(object input, int defaultValue)
		{
			int result;
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				result = DataConverter.CLng(input.ToString(), defaultValue);
			}
			else
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002758 File Offset: 0x00000958
		public static int CLng(string input, int defaultValue)
		{
			int result;
			if (!int.TryParse(input, out result))
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000277C File Offset: 0x0000097C
		public static float CSingle(object input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000279C File Offset: 0x0000099C
		public static float CSingle(string input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027BC File Offset: 0x000009BC
		public static float CSingle(object input, float defaultValue)
		{
			float result;
			if (!Convert.IsDBNull(input) && !object.Equals(input, null))
			{
				result = DataConverter.CSingle(input.ToString(), defaultValue);
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000027FC File Offset: 0x000009FC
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
