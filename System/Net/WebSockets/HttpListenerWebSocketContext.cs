using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;

namespace System.Net.WebSockets
{
	// Token: 0x0200022D RID: 557
	public class HttpListenerWebSocketContext : WebSocketContext
	{
		// Token: 0x06001490 RID: 5264 RVA: 0x0006C36C File Offset: 0x0006A56C
		internal HttpListenerWebSocketContext(Uri requestUri, NameValueCollection headers, CookieCollection cookieCollection, IPrincipal user, bool isAuthenticated, bool isLocal, bool isSecureConnection, string origin, IEnumerable<string> secWebSocketProtocols, string secWebSocketVersion, string secWebSocketKey, WebSocket webSocket)
		{
			this.m_CookieCollection = new CookieCollection();
			this.m_CookieCollection.Add(cookieCollection);
			this.m_Headers = new NameValueCollection(headers);
			this.m_User = HttpListenerWebSocketContext.CopyPrincipal(user);
			this.m_RequestUri = requestUri;
			this.m_IsAuthenticated = isAuthenticated;
			this.m_IsLocal = isLocal;
			this.m_IsSecureConnection = isSecureConnection;
			this.m_Origin = origin;
			this.m_SecWebSocketProtocols = secWebSocketProtocols;
			this.m_SecWebSocketVersion = secWebSocketVersion;
			this.m_SecWebSocketKey = secWebSocketKey;
			this.m_WebSocket = webSocket;
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x0006C3F6 File Offset: 0x0006A5F6
		public override Uri RequestUri
		{
			get
			{
				return this.m_RequestUri;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001492 RID: 5266 RVA: 0x0006C3FE File Offset: 0x0006A5FE
		public override NameValueCollection Headers
		{
			get
			{
				return this.m_Headers;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x0006C406 File Offset: 0x0006A606
		public override string Origin
		{
			get
			{
				return this.m_Origin;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x0006C40E File Offset: 0x0006A60E
		public override IEnumerable<string> SecWebSocketProtocols
		{
			get
			{
				return this.m_SecWebSocketProtocols;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x0006C416 File Offset: 0x0006A616
		public override string SecWebSocketVersion
		{
			get
			{
				return this.m_SecWebSocketVersion;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x0006C41E File Offset: 0x0006A61E
		public override string SecWebSocketKey
		{
			get
			{
				return this.m_SecWebSocketKey;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x0006C426 File Offset: 0x0006A626
		public override CookieCollection CookieCollection
		{
			get
			{
				return this.m_CookieCollection;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x0006C42E File Offset: 0x0006A62E
		public override IPrincipal User
		{
			get
			{
				return this.m_User;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x0006C436 File Offset: 0x0006A636
		public override bool IsAuthenticated
		{
			get
			{
				return this.m_IsAuthenticated;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0006C43E File Offset: 0x0006A63E
		public override bool IsLocal
		{
			get
			{
				return this.m_IsLocal;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x0006C446 File Offset: 0x0006A646
		public override bool IsSecureConnection
		{
			get
			{
				return this.m_IsSecureConnection;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x0006C44E File Offset: 0x0006A64E
		public override WebSocket WebSocket
		{
			get
			{
				return this.m_WebSocket;
			}
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x0006C458 File Offset: 0x0006A658
		private static IPrincipal CopyPrincipal(IPrincipal user)
		{
			IPrincipal result = null;
			if (user != null)
			{
				if (!(user is WindowsPrincipal))
				{
					HttpListenerBasicIdentity httpListenerBasicIdentity = user.Identity as HttpListenerBasicIdentity;
					if (httpListenerBasicIdentity != null)
					{
						result = new GenericPrincipal(new HttpListenerBasicIdentity(httpListenerBasicIdentity.Name, httpListenerBasicIdentity.Password), null);
					}
				}
				else
				{
					WindowsIdentity windowsIdentity = (WindowsIdentity)user.Identity;
					result = new WindowsPrincipal(HttpListener.CreateWindowsIdentity(windowsIdentity.Token, windowsIdentity.AuthenticationType, WindowsAccountType.Normal, true));
				}
			}
			return result;
		}

		// Token: 0x0400162B RID: 5675
		private Uri m_RequestUri;

		// Token: 0x0400162C RID: 5676
		private NameValueCollection m_Headers;

		// Token: 0x0400162D RID: 5677
		private CookieCollection m_CookieCollection;

		// Token: 0x0400162E RID: 5678
		private IPrincipal m_User;

		// Token: 0x0400162F RID: 5679
		private bool m_IsAuthenticated;

		// Token: 0x04001630 RID: 5680
		private bool m_IsLocal;

		// Token: 0x04001631 RID: 5681
		private bool m_IsSecureConnection;

		// Token: 0x04001632 RID: 5682
		private string m_Origin;

		// Token: 0x04001633 RID: 5683
		private IEnumerable<string> m_SecWebSocketProtocols;

		// Token: 0x04001634 RID: 5684
		private string m_SecWebSocketVersion;

		// Token: 0x04001635 RID: 5685
		private string m_SecWebSocketKey;

		// Token: 0x04001636 RID: 5686
		private WebSocket m_WebSocket;
	}
}
