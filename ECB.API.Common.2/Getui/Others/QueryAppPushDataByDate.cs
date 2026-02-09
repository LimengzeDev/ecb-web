using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000027 RID: 39
	internal class QueryAppPushDataByDate
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00007DE4 File Offset: 0x00005FE4
		public QueryAppPushDataByDate()
		{
			QueryAppPushDataByDate.HOST = ConfigHelper.GetConfigString("HOST");
			QueryAppPushDataByDate.APPID = ConfigHelper.GetConfigString("APPID");
			QueryAppPushDataByDate.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			QueryAppPushDataByDate.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007E38 File Offset: 0x00006038
		public static string queryAppPushDataByDate(string date)
		{
			IGtPush gtPush = new IGtPush(QueryAppPushDataByDate.HOST, QueryAppPushDataByDate.APPKEY, QueryAppPushDataByDate.MASTERSECRET);
			return gtPush.queryAppPushDataByDate(QueryAppPushDataByDate.APPID, date);
		}

		// Token: 0x040000BD RID: 189
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000BE RID: 190
		private static string APPID = "";

		// Token: 0x040000BF RID: 191
		private static string APPKEY = "";

		// Token: 0x040000C0 RID: 192
		private static string MASTERSECRET = "";
	}
}
