using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x02000151 RID: 337
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class StopRoutingHandler : IRouteHandler
	{
		// Token: 0x0600138C RID: 5004 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		protected virtual IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00038B2E File Offset: 0x00036D2E
		IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
		{
			return this.GetHttpHandler(requestContext);
		}
	}
}
