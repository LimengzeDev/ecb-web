using System;

namespace System.Net
{
	// Token: 0x0200010F RID: 271
	public interface IAuthenticationModule
	{
		// Token: 0x06000AF9 RID: 2809
		Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials);

		// Token: 0x06000AFA RID: 2810
		Authorization PreAuthenticate(WebRequest request, ICredentials credentials);

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000AFB RID: 2811
		bool CanPreAuthenticate { get; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000AFC RID: 2812
		string AuthenticationType { get; }
	}
}
