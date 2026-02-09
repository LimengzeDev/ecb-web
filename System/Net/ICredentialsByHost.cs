using System;

namespace System.Net
{
	// Token: 0x02000112 RID: 274
	[__DynamicallyInvokable]
	public interface ICredentialsByHost
	{
		// Token: 0x06000AFF RID: 2815
		[__DynamicallyInvokable]
		NetworkCredential GetCredential(string host, int port, string authenticationType);
	}
}
