using System;
using System.Text.RegularExpressions;
using System.Web;

namespace WJDC.Common
{
	// Token: 0x0200000A RID: 10
	public class IPHelper
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00003CFC File Offset: 0x00001EFC
		public static string GetIP()
		{
			string text = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString().Split(new char[]
			{
				','
			})[0].Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
			}
			if (string.IsNullOrEmpty(text))
			{
				text = HttpContext.Current.Request.UserHostAddress;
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

		// Token: 0x0600003A RID: 58 RVA: 0x00003DB4 File Offset: 0x00001FB4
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

		// Token: 0x0600003B RID: 59 RVA: 0x00003E24 File Offset: 0x00002024
		public static bool IsIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}
	}
}
