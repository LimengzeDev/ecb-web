using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000014 RID: 20
	public class TagInterface
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00006968 File Offset: 0x00004B68
		public TagInterface()
		{
			TagInterface.HOST = ConfigHelper.GetConfigString("HOST");
			TagInterface.APPID = ConfigHelper.GetConfigString("APPID");
			TagInterface.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			TagInterface.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000069BC File Offset: 0x00004BBC
		public static string setUserTag(string ClientId, List<string> list)
		{
			IGtPush gtPush = new IGtPush(TagInterface.HOST, TagInterface.APPKEY, TagInterface.MASTERSECRET);
			return gtPush.setClientTag(TagInterface.APPID, ClientId, list);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000069F4 File Offset: 0x00004BF4
		public static string getUserTags(string ClientId)
		{
			IGtPush gtPush = new IGtPush(TagInterface.HOST, TagInterface.APPKEY, TagInterface.MASTERSECRET);
			return gtPush.getUserTags(TagInterface.APPID, ClientId);
		}

		// Token: 0x04000077 RID: 119
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x04000078 RID: 120
		private static string APPID = "";

		// Token: 0x04000079 RID: 121
		private static string APPKEY = "";

		// Token: 0x0400007A RID: 122
		private static string MASTERSECRET = "";
	}
}
