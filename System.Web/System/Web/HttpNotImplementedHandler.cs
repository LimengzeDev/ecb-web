using System;

namespace System.Web
{
	// Token: 0x020000A8 RID: 168
	internal class HttpNotImplementedHandler : IHttpHandler
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x000031C1 File Offset: 0x000013C1
		internal HttpNotImplementedHandler()
		{
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00017F70 File Offset: 0x00016170
		public void ProcessRequest(HttpContext context)
		{
			throw new HttpException(501, SR.GetString("Method_for_path_not_implemented", new object[]
			{
				context.Request.HttpMethod,
				context.Request.Path
			}));
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
