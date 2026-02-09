using System;
using System.Text.RegularExpressions;
using System.Web;

namespace ECB.API.Common
{
	// Token: 0x0200002F RID: 47
	public class IPHelper
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00008F98 File Offset: 0x00007198
		public static string GetIP()
		{
			string text = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text.ToString().Split(new char[]
				{
					','
				})[0].Trim();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = HttpContext.Current.Request.UserHostAddress;
				}
				if (!string.IsNullOrEmpty(text2) && IPHelper.IsIP(text2))
				{
					return text2;
				}
			}
			return "127.0.0.1";
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00009064 File Offset: 0x00007264
		public static string GetHostAddress()
		{
			string text = HttpContext.Current.Request.UserHostAddress;
			if (string.IsNullOrEmpty(text))
			{
				text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
			}
			string result;
			if (!string.IsNullOrEmpty(text) && IPHelper.IsIP(text))
			{
				result = text;
			}
			else
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000090D4 File Offset: 0x000072D4
		public static bool IsIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}
	}
}
