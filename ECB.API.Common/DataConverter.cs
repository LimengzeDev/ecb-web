using System;

namespace ECB.API.Common
{
	// Token: 0x02000019 RID: 25
	public class DataConverter
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00006F49 File Offset: 0x00005149
		protected DataConverter()
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006F54 File Offset: 0x00005154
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

		// Token: 0x060000D7 RID: 215 RVA: 0x00006FB8 File Offset: 0x000051B8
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

		// Token: 0x060000D8 RID: 216 RVA: 0x00006FF8 File Offset: 0x000051F8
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

		// Token: 0x060000D9 RID: 217 RVA: 0x00007024 File Offset: 0x00005224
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

		// Token: 0x060000DA RID: 218 RVA: 0x00007050 File Offset: 0x00005250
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

		// Token: 0x060000DB RID: 219 RVA: 0x00007088 File Offset: 0x00005288
		public static decimal CDecimal(object input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000070A8 File Offset: 0x000052A8
		public static decimal CDecimal(string input)
		{
			return DataConverter.CDecimal(input, 0m);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000070C8 File Offset: 0x000052C8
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

		// Token: 0x060000DE RID: 222 RVA: 0x00007108 File Offset: 0x00005308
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

		// Token: 0x060000DF RID: 223 RVA: 0x00007130 File Offset: 0x00005330
		public static double CDouble(object input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007154 File Offset: 0x00005354
		public static double CDouble(string input)
		{
			return DataConverter.CDouble(input, 0.0);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00007178 File Offset: 0x00005378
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

		// Token: 0x060000E2 RID: 226 RVA: 0x000071BC File Offset: 0x000053BC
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

		// Token: 0x060000E3 RID: 227 RVA: 0x000071E4 File Offset: 0x000053E4
		public static int CLng(object input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007200 File Offset: 0x00005400
		public static int CLng(string input)
		{
			return DataConverter.CLng(input, 0);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000721C File Offset: 0x0000541C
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

		// Token: 0x060000E6 RID: 230 RVA: 0x00007258 File Offset: 0x00005458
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

		// Token: 0x060000E7 RID: 231 RVA: 0x00007280 File Offset: 0x00005480
		public static float CSingle(object input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000072A0 File Offset: 0x000054A0
		public static float CSingle(string input)
		{
			return DataConverter.CSingle(input, 0f);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000072C0 File Offset: 0x000054C0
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

		// Token: 0x060000EA RID: 234 RVA: 0x00007300 File Offset: 0x00005500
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
