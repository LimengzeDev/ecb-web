using System;
using System.Web;
using Newtonsoft.Json;

// Token: 0x0200023F RID: 575
public abstract class Handler
{
	// Token: 0x060010E1 RID: 4321 RVA: 0x001531EE File Offset: 0x001513EE
	public Handler(HttpContext context)
	{
		this.Request = context.Request;
		this.Response = context.Response;
		this.Context = context;
		this.Server = context.Server;
	}

	// Token: 0x060010E2 RID: 4322
	public abstract void Process();

	// Token: 0x060010E3 RID: 4323 RVA: 0x00153224 File Offset: 0x00151424
	protected void WriteJson(object response)
	{
		string text = this.Request["callback"];
		string text2 = JsonConvert.SerializeObject(response);
		if (string.IsNullOrWhiteSpace(text))
		{
			this.Response.AddHeader("Content-Type", "text/plain");
			this.Response.Write(text2);
		}
		else
		{
			this.Response.AddHeader("Content-Type", "application/javascript");
			this.Response.Write(string.Format("{0}({1});", text, text2));
		}
		this.Response.End();
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060010E4 RID: 4324 RVA: 0x001532AB File Offset: 0x001514AB
	// (set) Token: 0x060010E5 RID: 4325 RVA: 0x001532B3 File Offset: 0x001514B3
	public HttpRequest Request { get; private set; }

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060010E6 RID: 4326 RVA: 0x001532BC File Offset: 0x001514BC
	// (set) Token: 0x060010E7 RID: 4327 RVA: 0x001532C4 File Offset: 0x001514C4
	public HttpResponse Response { get; private set; }

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x060010E8 RID: 4328 RVA: 0x001532CD File Offset: 0x001514CD
	// (set) Token: 0x060010E9 RID: 4329 RVA: 0x001532D5 File Offset: 0x001514D5
	public HttpContext Context { get; private set; }

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060010EA RID: 4330 RVA: 0x001532DE File Offset: 0x001514DE
	// (set) Token: 0x060010EB RID: 4331 RVA: 0x001532E6 File Offset: 0x001514E6
	public HttpServerUtility Server { get; private set; }
}
