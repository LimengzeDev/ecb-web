using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x0200002A RID: 42
	public class TagInterface
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00007FD4 File Offset: 0x000061D4
		public TagInterface()
		{
			TagInterface.HOST = ConfigHelper.GetConfigString("HOST");
			TagInterface.APPID = ConfigHelper.GetConfigString("APPID");
			TagInterface.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			TagInterface.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00008028 File Offset: 0x00006228
		public static string setUserTag(string ClientId, List<string> list)
		{
			IGtPush gtPush = new IGtPush(TagInterface.HOST, TagInterface.APPKEY, TagInterface.MASTERSECRET);
			return gtPush.setClientTag(TagInterface.APPID, ClientId, list);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00008060 File Offset: 0x00006260
		public static string getUserTags(string ClientId)
		{
			IGtPush gtPush = new IGtPush(TagInterface.HOST, TagInterface.APPKEY, TagInterface.MASTERSECRET);
			return gtPush.getUserTags(TagInterface.APPID, ClientId);
		}

		// Token: 0x040000C8 RID: 200
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000C9 RID: 201
		private static string APPID = "";

		// Token: 0x040000CA RID: 202
		private static string APPKEY = "";

		// Token: 0x040000CB RID: 203
		private static string MASTERSECRET = "";
	}
}
