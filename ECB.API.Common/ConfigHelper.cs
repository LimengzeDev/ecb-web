using System;
using System.Configuration;

namespace ECB.API.Common
{
	// Token: 0x02000017 RID: 23
	public sealed class ConfigHelper
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00006CF0 File Offset: 0x00004EF0
		public static string GetConfigString(string key)
		{
			string cacheKey = "xySettings-" + key;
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
			return (obj == null) ? "" : obj.ToString();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006D84 File Offset: 0x00004F84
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

		// Token: 0x060000CC RID: 204 RVA: 0x00006DD8 File Offset: 0x00004FD8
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

		// Token: 0x060000CD RID: 205 RVA: 0x00006E34 File Offset: 0x00005034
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
