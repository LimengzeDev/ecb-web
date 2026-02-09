using System;

namespace System.Security.Authentication
{
	// Token: 0x0200043B RID: 1083
	[Flags]
	[__DynamicallyInvokable]
	public enum SslProtocols
	{
		// Token: 0x0400221E RID: 8734
		[__DynamicallyInvokable]
		None = 0,
		// Token: 0x0400221F RID: 8735
		[__DynamicallyInvokable]
		Ssl2 = 12,
		// Token: 0x04002220 RID: 8736
		[__DynamicallyInvokable]
		Ssl3 = 48,
		// Token: 0x04002221 RID: 8737
		[__DynamicallyInvokable]
		Tls = 192,
		// Token: 0x04002222 RID: 8738
		[__DynamicallyInvokable]
		Tls11 = 768,
		// Token: 0x04002223 RID: 8739
		[__DynamicallyInvokable]
		Tls12 = 3072,
		// Token: 0x04002224 RID: 8740
		Tls13 = 12288,
		// Token: 0x04002225 RID: 8741
		Default = 240
	}
}
