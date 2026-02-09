using System;
using System.Net.Http;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x0200000F RID: 15
	internal class HttpRequestMessageContextWrapper : HttpContextBase
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003F3E File Offset: 0x0000213E
		public HttpRequestMessageContextWrapper(string virtualPathRoot, HttpRequestMessage httpRequest)
		{
			this._httpWrapper = new HttpRequestMessageWrapper(virtualPathRoot, httpRequest);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003F53 File Offset: 0x00002153
		public override HttpRequestBase Request
		{
			get
			{
				return this._httpWrapper;
			}
		}

		// Token: 0x0400000C RID: 12
		private HttpRequestMessageWrapper _httpWrapper;
	}
}
