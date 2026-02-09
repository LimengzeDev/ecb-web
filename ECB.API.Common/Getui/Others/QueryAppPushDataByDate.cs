using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000011 RID: 17
	internal class QueryAppPushDataByDate
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00006778 File Offset: 0x00004978
		public QueryAppPushDataByDate()
		{
			QueryAppPushDataByDate.HOST = ConfigHelper.GetConfigString("HOST");
			QueryAppPushDataByDate.APPID = ConfigHelper.GetConfigString("APPID");
			QueryAppPushDataByDate.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			QueryAppPushDataByDate.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000067CC File Offset: 0x000049CC
		public static string queryAppPushDataByDate(string date)
		{
			IGtPush gtPush = new IGtPush(QueryAppPushDataByDate.HOST, QueryAppPushDataByDate.APPKEY, QueryAppPushDataByDate.MASTERSECRET);
			return gtPush.queryAppPushDataByDate(QueryAppPushDataByDate.APPID, date);
		}

		// Token: 0x0400006C RID: 108
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x0400006D RID: 109
		private static string APPID = "";

		// Token: 0x0400006E RID: 110
		private static string APPKEY = "";

		// Token: 0x0400006F RID: 111
		private static string MASTERSECRET = "";
	}
}
