using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x0200000F RID: 15
	public class GetClientStatus
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000663C File Offset: 0x0000483C
		public GetClientStatus()
		{
			GetClientStatus.HOST = ConfigHelper.GetConfigString("HOST");
			GetClientStatus.APPID = ConfigHelper.GetConfigString("APPID");
			GetClientStatus.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			GetClientStatus.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00006690 File Offset: 0x00004890
		public static string getUserStatus(string ClientId)
		{
			IGtPush gtPush = new IGtPush(GetClientStatus.HOST, GetClientStatus.APPKEY, GetClientStatus.MASTERSECRET);
			return gtPush.getClientIdStatus(GetClientStatus.APPID, ClientId);
		}

		// Token: 0x04000065 RID: 101
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x04000066 RID: 102
		private static string APPID = "";

		// Token: 0x04000067 RID: 103
		private static string APPKEY = "";

		// Token: 0x04000068 RID: 104
		private static string MASTERSECRET = "";
	}
}
