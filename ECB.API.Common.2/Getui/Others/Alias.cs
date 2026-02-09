using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using com.igetui.api.openservice.igetui;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x02000024 RID: 36
	internal class Alias
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x00007A40 File Offset: 0x00005C40
		public Alias()
		{
			Alias.HOST = ConfigHelper.GetConfigString("HOST");
			Alias.APPID = ConfigHelper.GetConfigString("APPID");
			Alias.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			Alias.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00007A94 File Offset: 0x00005C94
		public static void bindAlias()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.bindAlias(Alias.APPID, Alias.ALIAS, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007AD4 File Offset: 0x00005CD4
		public static void bindAliasAll()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			List<Target> list = new List<Target>();
			Target target = new Target();
			target.clientId = Alias.CLIENTID;
			target.alias = Alias.ALIAS;
			Target target2 = new Target();
			target2.clientId = "7c6edf411568c5db12e565425e4a381633";
			target2.alias = Alias.ALIAS1;
			list.Add(target);
			list.Add(target2);
			string value = gtPush.bindAlias(Alias.APPID, list);
			Console.WriteLine(value);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00007B60 File Offset: 0x00005D60
		private static void queryAlias()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.queryAlias(Alias.APPID, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00007B9C File Offset: 0x00005D9C
		public static void queryClientId()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.queryClientId(Alias.APPID, Alias.ALIAS);
			Console.WriteLine(value);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00007BD8 File Offset: 0x00005DD8
		public static void aliasUnBind()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.unBindAlias(Alias.APPID, Alias.ALIAS, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007C18 File Offset: 0x00005E18
		public static void aliasUnBindAll()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.unBindAliasAll(Alias.APPID, Alias.ALIAS);
			Console.WriteLine(value);
		}

		// Token: 0x040000AF RID: 175
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000B0 RID: 176
		private static string APPID = "";

		// Token: 0x040000B1 RID: 177
		private static string APPKEY = "";

		// Token: 0x040000B2 RID: 178
		private static string MASTERSECRET = "";

		// Token: 0x040000B3 RID: 179
		private static string CLIENTID = "e605a0db5ce3cca9b76b012978064940";

		// Token: 0x040000B4 RID: 180
		private static string ALIAS = "请输入别名";

		// Token: 0x040000B5 RID: 181
		private static string ALIAS1 = "";
	}
}
