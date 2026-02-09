using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;

namespace System.Net.WebSockets
{
	// Token: 0x02000234 RID: 564
	public abstract class WebSocketContext
	{
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600151A RID: 5402
		public abstract Uri RequestUri { get; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600151B RID: 5403
		public abstract NameValueCollection Headers { get; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600151C RID: 5404
		public abstract string Origin { get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600151D RID: 5405
		public abstract IEnumerable<string> SecWebSocketProtocols { get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600151E RID: 5406
		public abstract string SecWebSocketVersion { get; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600151F RID: 5407
		public abstract string SecWebSocketKey { get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001520 RID: 5408
		public abstract CookieCollection CookieCollection { get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001521 RID: 5409
		public abstract IPrincipal User { get; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001522 RID: 5410
		public abstract bool IsAuthenticated { get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001523 RID: 5411
		public abstract bool IsLocal { get; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001524 RID: 5412
		public abstract bool IsSecureConnection { get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001525 RID: 5413
		public abstract WebSocket WebSocket { get; }
	}
}
