using System;
using System.Configuration;

namespace OA.Common
{
	// Token: 0x02000017 RID: 23
	public sealed class ConfigHelper
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002910 File Offset: 0x00000B10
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

		// Token: 0x0600001A RID: 26 RVA: 0x00002980 File Offset: 0x00000B80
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

		// Token: 0x0600001B RID: 27 RVA: 0x000029C4 File Offset: 0x00000BC4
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

		// Token: 0x0600001C RID: 28 RVA: 0x00002A0C File Offset: 0x00000C0C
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
