using System;

namespace System.Web
{
	// Token: 0x020000CD RID: 205
	public interface IHttpAsyncHandler : IHttpHandler
	{
		// Token: 0x06000DE2 RID: 3554
		IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData);

		// Token: 0x06000DE3 RID: 3555
		void EndProcessRequest(IAsyncResult result);
	}
}
