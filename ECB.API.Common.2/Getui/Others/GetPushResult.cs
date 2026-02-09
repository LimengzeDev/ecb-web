using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000026 RID: 38
	public class GetPushResult
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x00007D5B File Offset: 0x00005F5B
		public GetPushResult()
		{
			GetPushResult.HOST = ConfigHelper.GetConfigString("HOST");
			GetPushResult.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			GetPushResult.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007D94 File Offset: 0x00005F94
		public static string getPushResult(string ContentId)
		{
			IGtPush gtPush = new IGtPush(GetPushResult.HOST, GetPushResult.APPKEY, GetPushResult.MASTERSECRET);
			return gtPush.getPushResult(ContentId);
		}

		// Token: 0x040000BA RID: 186
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000BB RID: 187
		private static string APPKEY = "";

		// Token: 0x040000BC RID: 188
		private static string MASTERSECRET = "";
	}
}
