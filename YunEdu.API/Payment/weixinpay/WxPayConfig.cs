using System;
using System.Web;
using YunEdu.Common;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x0200000D RID: 13
	public class WxPayConfig
	{
		// Token: 0x06000073 RID: 115 RVA: 0x0000582C File Offset: 0x00003A2C
		static WxPayConfig()
		{
			XMLDoc xmldoc = new XMLDoc();
			xmldoc.FilePath = HttpRuntime.AppDomainAppPath + "/config/wxpay.config";
			xmldoc.OpenXML();
			WxPayConfig.APPID = xmldoc.GetXmlNodeValue("/Root/APPID");
			WxPayConfig.MCHID = xmldoc.GetXmlNodeValue("/Root/MCHID");
			WxPayConfig.KEY = xmldoc.GetXmlNodeValue("/Root/KEY");
			WxPayConfig.NOTIFY_URL = xmldoc.GetXmlNodeValue("/Root/NOTIFY_URL");
			WxPayConfig.REPORT_LEVENL = int.Parse(xmldoc.GetXmlNodeValue("/Root/REPORT_LEVENL"));
			WxPayConfig.LOG_LEVENL = int.Parse(xmldoc.GetXmlNodeValue("/Root/LOG_LEVENL"));
		}

		// Token: 0x0400001D RID: 29
		public const string APPSECRET = "51c56b886b5be869567dd389b3e5d1d6";

		// Token: 0x0400001E RID: 30
		public const string SSLCERT_PATH = "cert/apiclient_cert.p12";

		// Token: 0x0400001F RID: 31
		public const string SSLCERT_PASSWORD = "1233410002";

		// Token: 0x04000020 RID: 32
		public const string IP = "8.8.8.8";

		// Token: 0x04000021 RID: 33
		public const string PROXY_URL = "";

		// Token: 0x04000022 RID: 34
		public static string APPID = "";

		// Token: 0x04000023 RID: 35
		public static string MCHID = "";

		// Token: 0x04000024 RID: 36
		public static string KEY = "";

		// Token: 0x04000025 RID: 37
		public static string NOTIFY_URL = "";

		// Token: 0x04000026 RID: 38
		public static int REPORT_LEVENL = 1;

		// Token: 0x04000027 RID: 39
		public static int LOG_LEVENL = 3;
	}
}
