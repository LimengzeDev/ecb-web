using System;

namespace System.Net.Security
{
	// Token: 0x02000358 RID: 856
	[Flags]
	[__DynamicallyInvokable]
	public enum SslPolicyErrors
	{
		// Token: 0x04001CE7 RID: 7399
		[__DynamicallyInvokable]
		None = 0,
		// Token: 0x04001CE8 RID: 7400
		[__DynamicallyInvokable]
		RemoteCertificateNotAvailable = 1,
		// Token: 0x04001CE9 RID: 7401
		[__DynamicallyInvokable]
		RemoteCertificateNameMismatch = 2,
		// Token: 0x04001CEA RID: 7402
		[__DynamicallyInvokable]
		RemoteCertificateChainErrors = 4
	}
}
