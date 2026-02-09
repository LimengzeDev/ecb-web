using System;

namespace System.Web
{
	// Token: 0x020000CE RID: 206
	public interface IHttpHandler
	{
		// Token: 0x06000DE4 RID: 3556
		void ProcessRequest(HttpContext context);

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000DE5 RID: 3557
		bool IsReusable { get; }
	}
}
