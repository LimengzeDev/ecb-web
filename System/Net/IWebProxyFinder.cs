using System;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x0200014F RID: 335
	internal interface IWebProxyFinder : IDisposable
	{
		// Token: 0x06000BA8 RID: 2984
		bool GetProxies(Uri destination, out IList<string> proxyList);

		// Token: 0x06000BA9 RID: 2985
		void Abort();

		// Token: 0x06000BAA RID: 2986
		void Reset();

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000BAB RID: 2987
		bool IsValid { get; }
	}
}
