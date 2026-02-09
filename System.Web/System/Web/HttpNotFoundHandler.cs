using System;

namespace System.Web
{
	// Token: 0x020000A5 RID: 165
	internal class HttpNotFoundHandler : IHttpHandler
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x000031C1 File Offset: 0x000013C1
		internal HttpNotFoundHandler()
		{
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00017EE4 File Offset: 0x000160E4
		public void ProcessRequest(HttpContext context)
		{
			PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_NOT_FOUND);
			throw new HttpException(404, SR.GetString("Path_not_found", new object[]
			{
				context.Request.Path
			}));
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
