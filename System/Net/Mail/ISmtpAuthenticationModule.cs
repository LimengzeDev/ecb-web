using System;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net.Mail
{
	// Token: 0x02000267 RID: 615
	internal interface ISmtpAuthenticationModule
	{
		// Token: 0x06001711 RID: 5905
		Authorization Authenticate(string challenge, NetworkCredential credentials, object sessionCookie, string spn, ChannelBinding channelBindingToken);

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001712 RID: 5906
		string AuthenticationType { get; }

		// Token: 0x06001713 RID: 5907
		void CloseContext(object sessionCookie);
	}
}
