using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x02000147 RID: 327
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RequestContext
	{
		// Token: 0x0600131E RID: 4894 RVA: 0x000031C1 File Offset: 0x000013C1
		public RequestContext()
		{
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000376EF File Offset: 0x000358EF
		public RequestContext(HttpContextBase httpContext, RouteData routeData)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (routeData == null)
			{
				throw new ArgumentNullException("routeData");
			}
			this.HttpContext = httpContext;
			this.RouteData = routeData;
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00037721 File Offset: 0x00035921
		// (set) Token: 0x06001321 RID: 4897 RVA: 0x00037729 File Offset: 0x00035929
		public virtual HttpContextBase HttpContext { get; set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001322 RID: 4898 RVA: 0x00037732 File Offset: 0x00035932
		// (set) Token: 0x06001323 RID: 4899 RVA: 0x0003773A File Offset: 0x0003593A
		public virtual RouteData RouteData { get; set; }
	}
}
