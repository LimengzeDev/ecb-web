using System;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000013 RID: 19
	public class StopTask
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x000068DF File Offset: 0x00004ADF
		public StopTask()
		{
			StopTask.HOST = ConfigHelper.GetConfigString("HOST");
			StopTask.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			StopTask.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006918 File Offset: 0x00004B18
		public static bool taskStop(string ContentId)
		{
			IGtPush gtPush = new IGtPush(StopTask.HOST, StopTask.APPKEY, StopTask.MASTERSECRET);
			return gtPush.stop(ContentId);
		}

		// Token: 0x04000074 RID: 116
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x04000075 RID: 117
		private static string APPKEY = "";

		// Token: 0x04000076 RID: 118
		private static string MASTERSECRET = "";
	}
}
