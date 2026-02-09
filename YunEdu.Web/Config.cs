using System;
using System.IO;
using System.Linq;
using System.Web;
using Newtonsoft.Json.Linq;

// Token: 0x0200023E RID: 574
public static class Config
{
	// Token: 0x060010D9 RID: 4313 RVA: 0x0015313C File Offset: 0x0015133C
	private static JObject BuildItems()
	{
		string json = File.ReadAllText(HttpContext.Current.Server.MapPath("config.json"));
		return JObject.Parse(json);
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060010DA RID: 4314 RVA: 0x00153169 File Offset: 0x00151369
	public static JObject Items
	{
		get
		{
			if (Config.noCache || Config._Items == null)
			{
				Config._Items = Config.BuildItems();
			}
			return Config._Items;
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x00153188 File Offset: 0x00151388
	public static T GetValue<T>(string key)
	{
		return Config.Items[key].Value<T>();
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x001531A2 File Offset: 0x001513A2
	public static string[] GetStringList(string key)
	{
		return (from x in Config.Items[key]
		select x.Value<string>()).ToArray<string>();
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x001531D6 File Offset: 0x001513D6
	public static string GetString(string key)
	{
		return Config.GetValue<string>(key);
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x001531DE File Offset: 0x001513DE
	public static int GetInt(string key)
	{
		return Config.GetValue<int>(key);
	}

	// Token: 0x0400203C RID: 8252
	private static bool noCache = true;

	// Token: 0x0400203D RID: 8253
	private static JObject _Items;
}
