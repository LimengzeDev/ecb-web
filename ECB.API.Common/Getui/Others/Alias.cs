using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using com.igetui.api.openservice.igetui;
using ECB.API.Common;

namespace Getui.Others
{
	// Token: 0x0200000E RID: 14
	internal class Alias
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000063D4 File Offset: 0x000045D4
		public Alias()
		{
			Alias.HOST = ConfigHelper.GetConfigString("HOST");
			Alias.APPID = ConfigHelper.GetConfigString("APPID");
			Alias.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			Alias.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00006428 File Offset: 0x00004628
		public static void bindAlias()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.bindAlias(Alias.APPID, Alias.ALIAS, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006468 File Offset: 0x00004668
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

		// Token: 0x060000A4 RID: 164 RVA: 0x000064F4 File Offset: 0x000046F4
		private static void queryAlias()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.queryAlias(Alias.APPID, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00006530 File Offset: 0x00004730
		public static void queryClientId()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.queryClientId(Alias.APPID, Alias.ALIAS);
			Console.WriteLine(value);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000656C File Offset: 0x0000476C
		public static void aliasUnBind()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.unBindAlias(Alias.APPID, Alias.ALIAS, Alias.CLIENTID);
			Console.WriteLine(value);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000065AC File Offset: 0x000047AC
		public static void aliasUnBindAll()
		{
			IGtPush gtPush = new IGtPush(Alias.HOST, Alias.APPKEY, Alias.MASTERSECRET);
			string value = gtPush.unBindAliasAll(Alias.APPID, Alias.ALIAS);
			Console.WriteLine(value);
		}

		// Token: 0x0400005E RID: 94
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x0400005F RID: 95
		private static string APPID = "";

		// Token: 0x04000060 RID: 96
		private static string APPKEY = "";

		// Token: 0x04000061 RID: 97
		private static string MASTERSECRET = "";

		// Token: 0x04000062 RID: 98
		private static string CLIENTID = "e605a0db5ce3cca9b76b012978064940";

		// Token: 0x04000063 RID: 99
		private static string ALIAS = "请输入别名";

		// Token: 0x04000064 RID: 100
		private static string ALIAS1 = "";
	}
}
