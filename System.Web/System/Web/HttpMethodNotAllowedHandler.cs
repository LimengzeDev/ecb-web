using System;

namespace System.Web
{
	// Token: 0x020000A7 RID: 167
	internal class HttpMethodNotAllowedHandler : IHttpHandler
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x000031C1 File Offset: 0x000013C1
		internal HttpMethodNotAllowedHandler()
		{
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00017F46 File Offset: 0x00016146
		public void ProcessRequest(HttpContext context)
		{
			throw new HttpException(405, SR.GetString("Path_forbidden", new object[]
			{
				context.Request.HttpMethod
			}));
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
