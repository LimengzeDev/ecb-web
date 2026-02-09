using System;
using System.Linq;
using System.Web;

// Token: 0x02000241 RID: 577
public class CrawlerHandler : Handler
{
	// Token: 0x060010EE RID: 4334 RVA: 0x00153305 File Offset: 0x00151505
	public CrawlerHandler(HttpContext context) : base(context)
	{
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00153688 File Offset: 0x00151888
	public override void Process()
	{
		this.Sources = base.Request.Form.GetValues("source[]");
		if (this.Sources == null || this.Sources.Length == 0)
		{
			base.WriteJson(new
			{
				state = "参数错误：没有指定抓取源"
			});
			return;
		}
		this.Crawlers = (from x in this.Sources
		select new Crawler(x, base.Server).Fetch()).ToArray<Crawler>();
		base.WriteJson(new
		{
			state = "SUCCESS",
			list = from x in this.Crawlers
			select new
			{
				state = x.State,
				source = x.SourceUrl,
				url = x.ServerUrl
			}
		});
	}

	// Token: 0x04002043 RID: 8259
	private string[] Sources;

	// Token: 0x04002044 RID: 8260
	private Crawler[] Crawlers;
}
