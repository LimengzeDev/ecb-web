using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000025 RID: 37
	public class GetClientStatus
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00007CA8 File Offset: 0x00005EA8
		public GetClientStatus()
		{
			GetClientStatus.HOST = ConfigHelper.GetConfigString("HOST");
			GetClientStatus.APPID = ConfigHelper.GetConfigString("APPID");
			GetClientStatus.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			GetClientStatus.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00007CFC File Offset: 0x00005EFC
		public static string getUserStatus(string ClientId)
		{
			IGtPush gtPush = new IGtPush(GetClientStatus.HOST, GetClientStatus.APPKEY, GetClientStatus.MASTERSECRET);
			return gtPush.getClientIdStatus(GetClientStatus.APPID, ClientId);
		}

		// Token: 0x040000B6 RID: 182
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000B7 RID: 183
		private static string APPID = "";

		// Token: 0x040000B8 RID: 184
		private static string APPKEY = "";

		// Token: 0x040000B9 RID: 185
		private static string MASTERSECRET = "";
	}
}
