using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000010 RID: 16
	public class GetPushResult
	{
		// Token: 0x060000AC RID: 172 RVA: 0x000066EF File Offset: 0x000048EF
		public GetPushResult()
		{
			GetPushResult.HOST = ConfigHelper.GetConfigString("HOST");
			GetPushResult.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			GetPushResult.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006728 File Offset: 0x00004928
		public static string getPushResult(string ContentId)
		{
			IGtPush gtPush = new IGtPush(GetPushResult.HOST, GetPushResult.APPKEY, GetPushResult.MASTERSECRET);
			return gtPush.getPushResult(ContentId);
		}

		// Token: 0x04000069 RID: 105
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x0400006A RID: 106
		private static string APPKEY = "";

		// Token: 0x0400006B RID: 107
		private static string MASTERSECRET = "";
	}
}
