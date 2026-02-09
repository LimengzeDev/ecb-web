using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000029 RID: 41
	public class StopTask
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00007F4B File Offset: 0x0000614B
		public StopTask()
		{
			StopTask.HOST = ConfigHelper.GetConfigString("HOST");
			StopTask.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			StopTask.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007F84 File Offset: 0x00006184
		public static bool taskStop(string ContentId)
		{
			IGtPush gtPush = new IGtPush(StopTask.HOST, StopTask.APPKEY, StopTask.MASTERSECRET);
			return gtPush.stop(ContentId);
		}

		// Token: 0x040000C5 RID: 197
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000C6 RID: 198
		private static string APPKEY = "";

		// Token: 0x040000C7 RID: 199
		private static string MASTERSECRET = "";
	}
}
