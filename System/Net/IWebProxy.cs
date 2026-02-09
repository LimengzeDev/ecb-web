using System;

namespace System.Net
{
	// Token: 0x0200014E RID: 334
	[__DynamicallyInvokable]
	public interface IWebProxy
	{
		// Token: 0x06000BA4 RID: 2980
		[__DynamicallyInvokable]
		Uri GetProxy(Uri destination);

		// Token: 0x06000BA5 RID: 2981
		[__DynamicallyInvokable]
		bool IsBypassed(Uri host);

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000BA6 RID: 2982
		// (set) Token: 0x06000BA7 RID: 2983
		[__DynamicallyInvokable]
		ICredentials Credentials { [__DynamicallyInvokable] get; [__DynamicallyInvokable] set; }
	}
}
