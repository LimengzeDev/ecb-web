using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x02000153 RID: 339
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class UrlRoutingHandler : IHttpHandler
	{
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00038B37 File Offset: 0x00036D37
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x00038B52 File Offset: 0x00036D52
		public RouteCollection RouteCollection
		{
			get
			{
				if (this._routeCollection == null)
				{
					this._routeCollection = RouteTable.Routes;
				}
				return this._routeCollection;
			}
			set
			{
				this._routeCollection = value;
			}
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00038B5B File Offset: 0x00036D5B
		protected virtual void ProcessRequest(HttpContext httpContext)
		{
			this.ProcessRequest(new HttpContextWrapper(httpContext));
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00038B6C File Offset: 0x00036D6C
		protected virtual void ProcessRequest(HttpContextBase httpContext)
		{
			RouteData routeData = this.RouteCollection.GetRouteData(httpContext);
			if (routeData == null)
			{
				throw new HttpException(404, SR.GetString("UrlRoutingHandler_NoRouteMatches"));
			}
			IRouteHandler routeHandler = routeData.RouteHandler;
			if (routeHandler == null)
			{
				throw new InvalidOperationException(SR.GetString("UrlRoutingModule_NoRouteHandler"));
			}
			RequestContext requestContext = new RequestContext(httpContext, routeData);
			IHttpHandler httpHandler = routeHandler.GetHttpHandler(requestContext);
			if (httpHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("UrlRoutingModule_NoHttpHandler"), new object[]
				{
					routeHandler.GetType()
				}));
			}
			this.VerifyAndProcessRequest(httpHandler, httpContext);
		}

		// Token: 0x06001397 RID: 5015
		protected abstract void VerifyAndProcessRequest(IHttpHandler httpHandler, HttpContextBase httpContext);

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x00038BFC File Offset: 0x00036DFC
		bool IHttpHandler.IsReusable
		{
			get
			{
				return this.IsReusable;
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x00038C04 File Offset: 0x00036E04
		void IHttpHandler.ProcessRequest(HttpContext context)
		{
			this.ProcessRequest(context);
		}

		// Token: 0x040014E0 RID: 5344
		private RouteCollection _routeCollection;
	}
}
