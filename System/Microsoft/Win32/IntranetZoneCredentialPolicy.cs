using System;
using System.Net;

namespace Microsoft.Win32
{
	// Token: 0x02000029 RID: 41
	public class IntranetZoneCredentialPolicy : ICredentialPolicy
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000F3C2 File Offset: 0x0000D5C2
		public IntranetZoneCredentialPolicy()
		{
			ExceptionHelper.ControlPolicyPermission.Demand();
			this._ManagerRef = (IInternetSecurityManager)new InternetSecurityManager();
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000F3E4 File Offset: 0x0000D5E4
		public virtual bool ShouldSendCredential(Uri challengeUri, WebRequest request, NetworkCredential credential, IAuthenticationModule authModule)
		{
			int num;
			this._ManagerRef.MapUrlToZone(challengeUri.AbsoluteUri, out num, 0);
			return num == 1;
		}

		// Token: 0x0400038E RID: 910
		private const int URLZONE_INTRANET = 1;

		// Token: 0x0400038F RID: 911
		private IInternetSecurityManager _ManagerRef;
	}
}
