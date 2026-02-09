using System;
using System.Web;

// Token: 0x02000240 RID: 576
public class ConfigHandler : Handler
{
	// Token: 0x060010EC RID: 4332 RVA: 0x001532EF File Offset: 0x001514EF
	public ConfigHandler(HttpContext context) : base(context)
	{
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x001532F8 File Offset: 0x001514F8
	public override void Process()
	{
		base.WriteJson(Config.Items);
	}
}
