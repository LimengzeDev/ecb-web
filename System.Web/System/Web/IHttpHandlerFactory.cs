using System;

namespace System.Web
{
	// Token: 0x020000CF RID: 207
	public interface IHttpHandlerFactory
	{
		// Token: 0x06000DE6 RID: 3558
		IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated);

		// Token: 0x06000DE7 RID: 3559
		void ReleaseHandler(IHttpHandler handler);
	}
}
