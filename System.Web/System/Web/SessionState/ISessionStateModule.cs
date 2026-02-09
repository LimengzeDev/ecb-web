using System;
using System.Threading.Tasks;

namespace System.Web.SessionState
{
	// Token: 0x02000125 RID: 293
	public interface ISessionStateModule : IHttpModule
	{
		// Token: 0x0600119C RID: 4508
		void ReleaseSessionState(HttpContext context);

		// Token: 0x0600119D RID: 4509
		Task ReleaseSessionStateAsync(HttpContext context);
	}
}
