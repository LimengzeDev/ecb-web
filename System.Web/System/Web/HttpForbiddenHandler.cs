using System;

namespace System.Web
{
	// Token: 0x020000A6 RID: 166
	internal class HttpForbiddenHandler : IHttpHandler
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x000031C1 File Offset: 0x000013C1
		internal HttpForbiddenHandler()
		{
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00017F15 File Offset: 0x00016115
		public void ProcessRequest(HttpContext context)
		{
			PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_NOT_FOUND);
			throw new HttpException(403, SR.GetString("Path_forbidden", new object[]
			{
				context.Request.Path
			}));
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
