using System;
using System.Web;

// Token: 0x02000245 RID: 581
public class NotSupportedHandler : Handler
{
	// Token: 0x06001104 RID: 4356 RVA: 0x00154053 File Offset: 0x00152253
	public NotSupportedHandler(HttpContext context) : base(context)
	{
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0015405C File Offset: 0x0015225C
	public override void Process()
	{
		base.WriteJson(new
		{
			state = "action 参数为空或者 action 不被支持。"
		});
	}
}
