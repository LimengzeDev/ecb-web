using System;

namespace System.Web.Routing
{
	// Token: 0x02000152 RID: 338
	internal sealed class UrlAuthFailureHandler : IHttpHandler
	{
		// Token: 0x0600138F RID: 5007 RVA: 0x00003BC7 File Offset: 0x00001DC7
		public void ProcessRequest(HttpContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x000098C3 File Offset: 0x00007AC3
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
