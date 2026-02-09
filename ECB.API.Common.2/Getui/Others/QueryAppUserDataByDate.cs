using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000028 RID: 40
	internal class QueryAppUserDataByDate
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00007E98 File Offset: 0x00006098
		public QueryAppUserDataByDate()
		{
			QueryAppUserDataByDate.HOST = ConfigHelper.GetConfigString("HOST");
			QueryAppUserDataByDate.APPID = ConfigHelper.GetConfigString("APPID");
			QueryAppUserDataByDate.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			QueryAppUserDataByDate.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007EEC File Offset: 0x000060EC
		public static string queryAppUserDataByDate(string date)
		{
			IGtPush gtPush = new IGtPush(QueryAppUserDataByDate.HOST, QueryAppUserDataByDate.APPKEY, QueryAppUserDataByDate.MASTERSECRET);
			return gtPush.queryAppUserDataByDate(QueryAppUserDataByDate.APPID, date);
		}

		// Token: 0x040000C1 RID: 193
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000C2 RID: 194
		private static string APPID = "";

		// Token: 0x040000C3 RID: 195
		private static string APPKEY = "";

		// Token: 0x040000C4 RID: 196
		private static string MASTERSECRET = "";
	}
}
