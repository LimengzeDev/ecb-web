using System;
using System.Net.WebSockets;

namespace System.Net
{
	// Token: 0x02000139 RID: 313
	internal class WebSocketHttpRequestCreator : IWebRequestCreate
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x0003DE55 File Offset: 0x0003C055
		public WebSocketHttpRequestCreator(bool usingHttps)
		{
			this.m_httpScheme = (usingHttps ? Uri.UriSchemeHttps : Uri.UriSchemeHttp);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0003DE74 File Offset: 0x0003C074
		public WebRequest Create(Uri Uri)
		{
			HttpWebRequest result = new HttpWebRequest(new UriBuilder(Uri)
			{
				Scheme = this.m_httpScheme
			}.Uri, null, true, "WebSocket" + Guid.NewGuid());
			WebSocketHelpers.PrepareWebRequest(ref result);
			return result;
		}

		// Token: 0x0400106D RID: 4205
		private string m_httpScheme;
	}
}
