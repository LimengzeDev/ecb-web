using System;
using System.Web.Routing;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000023 RID: 35
	public class HttpControllerRouteHandler : IRouteHandler
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x00005D29 File Offset: 0x00003F29
		protected HttpControllerRouteHandler()
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00005D31 File Offset: 0x00003F31
		public static HttpControllerRouteHandler Instance
		{
			get
			{
				return HttpControllerRouteHandler._instance.Value;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005D3D File Offset: 0x00003F3D
		IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
		{
			return this.GetHttpHandler(requestContext);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005D46 File Offset: 0x00003F46
		protected virtual IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			return new HttpControllerHandler(requestContext.RouteData);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005D5C File Offset: 0x00003F5C
		// Note: this type is marked as 'beforefieldinit'.
		static HttpControllerRouteHandler()
		{
			bool isThreadSafe = true;
			HttpControllerRouteHandler._instance = new Lazy<HttpControllerRouteHandler>(() => new HttpControllerRouteHandler(), isThreadSafe);
		}

		// Token: 0x04000033 RID: 51
		private static readonly Lazy<HttpControllerRouteHandler> _instance;
	}
}
