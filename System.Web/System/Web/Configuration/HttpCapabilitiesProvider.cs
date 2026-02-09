using System;

namespace System.Web.Configuration
{
	// Token: 0x020006F2 RID: 1778
	public abstract class HttpCapabilitiesProvider
	{
		// Token: 0x060055E2 RID: 21986
		public abstract HttpBrowserCapabilities GetBrowserCapabilities(HttpRequest request);
	}
}
