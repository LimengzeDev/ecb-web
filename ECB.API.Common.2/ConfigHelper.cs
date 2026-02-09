using System;
using System.Configuration;

namespace ECB.API.Common
{
	// Token: 0x02000014 RID: 20
	public sealed class ConfigHelper
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00002294 File Offset: 0x00000494
		public static string GetConfigString(string key)
		{
			string cacheKey = "xySettings-" + key;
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

		// Token: 0x0600000E RID: 14 RVA: 0x00002320 File Offset: 0x00000520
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

		// Token: 0x0600000F RID: 15 RVA: 0x00002378 File Offset: 0x00000578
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

		// Token: 0x06000010 RID: 16 RVA: 0x000023D8 File Offset: 0x000005D8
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
