using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000012 RID: 18
	internal class QueryAppUserDataByDate
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x0000682C File Offset: 0x00004A2C
		public QueryAppUserDataByDate()
		{
			QueryAppUserDataByDate.HOST = ConfigHelper.GetConfigString("HOST");
			QueryAppUserDataByDate.APPID = ConfigHelper.GetConfigString("APPID");
			QueryAppUserDataByDate.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			QueryAppUserDataByDate.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006880 File Offset: 0x00004A80
		public static string queryAppUserDataByDate(string date)
		{
			IGtPush gtPush = new IGtPush(QueryAppUserDataByDate.HOST, QueryAppUserDataByDate.APPKEY, QueryAppUserDataByDate.MASTERSECRET);
			return gtPush.queryAppUserDataByDate(QueryAppUserDataByDate.APPID, date);
		}

		// Token: 0x04000070 RID: 112
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x04000071 RID: 113
		private static string APPID = "";

		// Token: 0x04000072 RID: 114
		private static string APPKEY = "";

		// Token: 0x04000073 RID: 115
		private static string MASTERSECRET = "";
	}
}
