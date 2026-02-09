using System;

namespace System.Net
{
	// Token: 0x020001B8 RID: 440
	internal interface ISessionAuthenticationModule : IAuthenticationModule
	{
		// Token: 0x06001136 RID: 4406
		bool Update(string challenge, WebRequest webRequest);

		// Token: 0x06001137 RID: 4407
		void ClearSession(WebRequest webRequest);

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001138 RID: 4408
		bool CanUseDefaultCredentials { get; }
	}
}
