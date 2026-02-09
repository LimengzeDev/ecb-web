using System;
using System.Configuration;

namespace YunEdu.Common
{
	// Token: 0x0200000E RID: 14
	public sealed class ConfigHelper
	{
		// Token: 0x06000071 RID: 113 RVA: 0x000067E4 File Offset: 0x000057E4
		public static string GetConfigString(string key)
		{
			string cacheKey = "AppSettings-" + key;
			object obj = DataCache.GetCache(cacheKey);
			bool flag = obj == null;
			if (flag)
			{
				try
				{
					obj = ConfigurationManager.AppSettings[key];
					bool flag2 = obj != null;
					if (flag2)
					{
						DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes(180.0), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return obj.ToString();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00006870 File Offset: 0x00005870
		public static bool GetConfigBool(string key)
		{
			bool result = false;
			string configString = ConfigHelper.GetConfigString(key);
			bool flag = configString != null && string.Empty != configString;
			if (flag)
			{
				try
				{
					result = bool.Parse(configString);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000068C4 File Offset: 0x000058C4
		public static decimal GetConfigDecimal(string key)
		{
			decimal result = 0m;
			string configString = ConfigHelper.GetConfigString(key);
			bool flag = configString != null && string.Empty != configString;
			if (flag)
			{
				try
				{
					result = decimal.Parse(configString);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00006920 File Offset: 0x00005920
		public static int GetConfigInt(string key)
		{
			int result = 0;
			string configString = ConfigHelper.GetConfigString(key);
			bool flag = configString != null && string.Empty != configString;
			if (flag)
			{
				try
				{
					result = int.Parse(configString);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}
	}
}
