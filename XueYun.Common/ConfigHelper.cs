using System;
using System.Configuration;

namespace XueYun.Common
{
	// Token: 0x02000013 RID: 19
	public sealed class ConfigHelper
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002188 File Offset: 0x00000388
		public static string GetConfigString(string key)
		{
			string cacheKey = "AppSettings-" + key;
			object obj = DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = ConfigurationManager.AppSettings[key];
					if (obj != null)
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

		// Token: 0x06000007 RID: 7 RVA: 0x00002214 File Offset: 0x00000414
		public static bool GetConfigBool(string key)
		{
			bool result = false;
			string configString = ConfigHelper.GetConfigString(key);
			if (configString != null && string.Empty != configString)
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

		// Token: 0x06000008 RID: 8 RVA: 0x0000226C File Offset: 0x0000046C
		public static DateTime GetConfigDate(string key)
		{
			DateTime result = DateTime.MinValue;
			string configString = ConfigHelper.GetConfigString(key);
			if (configString != null && string.Empty != configString)
			{
				try
				{
					result = DateTime.Parse(configString);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022C8 File Offset: 0x000004C8
		public static decimal GetConfigDecimal(string key)
		{
			decimal result = 0m;
			string configString = ConfigHelper.GetConfigString(key);
			if (configString != null && string.Empty != configString)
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

		// Token: 0x0600000A RID: 10 RVA: 0x00002328 File Offset: 0x00000528
		public static int GetConfigInt(string key)
		{
			int result = 0;
			string configString = ConfigHelper.GetConfigString(key);
			if (configString != null && string.Empty != configString)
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
