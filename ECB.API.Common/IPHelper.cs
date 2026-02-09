using System;
using System.Text.RegularExpressions;
using System.Web;

namespace ECB.API.Common
{
	// Token: 0x02000021 RID: 33
	public class IPHelper
	{
		// Token: 0x0600015F RID: 351 RVA: 0x0000B554 File Offset: 0x00009754
		public static string GetIP()
		{
			string text = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
			bool flag = !string.IsNullOrEmpty(text);
			if (flag)
			{
				string text2 = text.ToString().Split(new char[]
				{
					','
				})[0].Trim();
				bool flag2 = string.IsNullOrEmpty(text2);
				if (flag2)
				{
					text2 = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
				}
				bool flag3 = string.IsNullOrEmpty(text2);
				if (flag3)
				{
					text2 = HttpContext.Current.Request.UserHostAddress;
				}
				bool flag4 = !string.IsNullOrEmpty(text2) && IPHelper.IsIP(text2);
				if (flag4)
				{
					return text2;
				}
			}
			return "127.0.0.1";
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000B618 File Offset: 0x00009818
		public static string GetHostAddress()
		{
			string text = HttpContext.Current.Request.UserHostAddress;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
			}
			bool flag2 = !string.IsNullOrEmpty(text) && IPHelper.IsIP(text);
			string result;
			if (flag2)
			{
				result = text;
			}
			else
			{
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B680 File Offset: 0x00009880
		public static bool IsIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}
	}
}
