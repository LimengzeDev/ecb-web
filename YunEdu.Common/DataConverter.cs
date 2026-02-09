using System;

namespace YunEdu.Common
{
	// Token: 0x0200001D RID: 29
	public class DataConverter
	{
		// Token: 0x060000BB RID: 187 RVA: 0x0000A3DD File Offset: 0x000093DD
		protected DataConverter()
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000A3E8 File Offset: 0x000093E8
		public static bool CBoolean(string input)
		{
			bool flag = false;
			bool flag2 = string.IsNullOrEmpty(input);
			bool result;
			if (flag2)
			{
				result = flag;
			}
			else
			{
				input = input.Trim();
				bool flag3 = string.Compare(input, "true", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(input, "yes", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(input, "1", StringComparison.OrdinalIgnoreCase) != 0;
				result = (!flag3 || flag);
			}
			return result;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000A44C File Offset: 0x0000944C
		public static DateTime CDate(object input)
		{
			bool flag = !Convert.IsDBNull(input) && !object.Equals(input, null);
			DateTime result;
			if (flag)
			{
				result = DataConverter.CDate(input.ToString());
			}
			else
			{
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000A48C File Offset: 0x0000948C
		public static DateTime CDate(string input)
		{
			DateTime now;
			bool flag = !DateTime.TryParse(input, out now);
			if (flag)
			{
				now = DateTime.Now;
			}
			return now;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000A4B8 File Offset: 0x000094B8
		public static DateTime? CDate(string input, DateTime? outTime)
		{
			DateTime value;
			bool flag = !DateTime.TryParse(input, out value);
			DateTime? result;
			if (flag)
			{
				result = outTime;
			}
			else
			{
				result = new DateTime?(value);
			}
			return result;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000A4E4 File Offset: 0x000094E4
		public static string CDateString(string input)
		{
			DateTime dateTime;
			bool flag = !DateTime.TryParse(input, out dateTime);
			string result;
			if (flag)
			{
				result = string.Empty;
			}
			else
			{
				result = dateTime.ToString("yyyy-MM-dd");
			}
			return result;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000A51C File Offset: 0x0000951C
		public static decimal CDecimal(object input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000A53C File Offset: 0x0000953C
		public static decimal CDecimal(string input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000A55C File Offset: 0x0000955C
		public static decimal CDecimal(object input, decimal defaultValue)
		{
			bool flag = !Convert.IsDBNull(input) && !object.Equals(input, null);
			decimal result;
			if (flag)
			{
				result = DataConverter.CDecimal(input.ToString(), defaultValue);
			}
			else
			{
				result = 0m;
			}
			return result;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000A59C File Offset: 0x0000959C
		public static decimal CDecimal(string input, decimal defaultValue)
		{
			decimal result;
			bool flag = !decimal.TryParse(input, out result);
			if (flag)
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000A5C4 File Offset: 0x000095C4
		public static double CDouble(object input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000A5E8 File Offset: 0x000095E8
		public static double CDouble(string input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000A60C File Offset: 0x0000960C
		public static double CDouble(object input, double defaultValue)
		{
			bool flag = !Convert.IsDBNull(input) && !object.Equals(input, null);
			double result;
			if (flag)
			{
				result = DataConverter.CDouble(input.ToString(), defaultValue);
			}
			else
			{
				result = 0.0;
			}
			return result;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000A650 File Offset: 0x00009650
		public static double CDouble(string input, double defaultValue)
		{
			double num;
			bool flag = !double.TryParse(input, out num);
			double result;
			if (flag)
			{
				result = defaultValue;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000A678 File Offset: 0x00009678
		public static int CLng(object input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000A694 File Offset: 0x00009694
		public static int CLng(string input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000A6B0 File Offset: 0x000096B0
		public static int CLng(object input, int defaultValue)
		{
			bool flag = !Convert.IsDBNull(input) && !object.Equals(input, null);
			int result;
			if (flag)
			{
				result = DataConverter.CLng(input.ToString(), defaultValue);
			}
			else
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000A6EC File Offset: 0x000096EC
		public static int CLng(string input, int defaultValue)
		{
			int result;
			bool flag = !int.TryParse(input, out result);
			if (flag)
			{
				result = defaultValue;
			}
			return result;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000A714 File Offset: 0x00009714
		public static float CSingle(object input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000A734 File Offset: 0x00009734
		public static float CSingle(string input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000A754 File Offset: 0x00009754
		public static float CSingle(object input, float defaultValue)
		{
			bool flag = !Convert.IsDBNull(input) && !object.Equals(input, null);
			float result;
			if (flag)
			{
				result = DataConverter.CSingle(input.ToString(), defaultValue);
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000A794 File Offset: 0x00009794
		public static float CSingle(string input, float defaultValue)
		{
			float result;
			bool flag = !float.TryParse(input, out result);
			if (flag)
			{
				result = defaultValue;
			}
			return result;
		}
	}
}
