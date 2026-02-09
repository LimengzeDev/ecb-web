using System;
using System.IO;
using System.Web;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x02000009 RID: 9
	public class WxLog
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00004170 File Offset: 0x00002370
		public static void Debug(string className, string content)
		{
			if (WxPayConfig.LOG_LEVENL >= 3)
			{
				WxLog.WriteLog("DEBUG", className, content);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000419C File Offset: 0x0000239C
		public static void Info(string className, string content)
		{
			if (WxPayConfig.LOG_LEVENL >= 2)
			{
				WxLog.WriteLog("INFO", className, content);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000041C8 File Offset: 0x000023C8
		public static void Error(string className, string content)
		{
			if (WxPayConfig.LOG_LEVENL >= 1)
			{
				WxLog.WriteLog("ERROR", className, content);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000041F4 File Offset: 0x000023F4
		protected static void WriteLog(string type, string className, string content)
		{
			if (!Directory.Exists(WxLog.path))
			{
				Directory.CreateDirectory(WxLog.path);
			}
			string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
			string text2 = WxLog.path + "/" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
			StreamWriter streamWriter = File.AppendText(text2);
			string value = string.Concat(new string[]
			{
				text,
				" ",
				type,
				" ",
				className,
				": ",
				content
			});
			streamWriter.WriteLine(value);
			streamWriter.Close();
		}

		// Token: 0x0400001B RID: 27
		public static string path = HttpContext.Current.Request.PhysicalApplicationPath + "wxpaylogs";
	}
}
