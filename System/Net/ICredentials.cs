using System;

namespace System.Net
{
	// Token: 0x02000111 RID: 273
	[__DynamicallyInvokable]
	public interface ICredentials
	{
		// Token: 0x06000AFE RID: 2814
		[__DynamicallyInvokable]
		NetworkCredential GetCredential(Uri uri, string authType);
	}
}
