using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Web.Security;

namespace System.Web.Routing
{
	// Token: 0x02000154 RID: 340
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class UrlRoutingModule : IHttpModule
	{
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x00038C0D File Offset: 0x00036E0D
		// (set) Token: 0x0600139C RID: 5020 RVA: 0x00038C28 File Offset: 0x00036E28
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

		// Token: 0x0600139D RID: 5021 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void Dispose()
		{
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00038C34 File Offset: 0x00036E34
		protected virtual void Init(HttpApplication application)
		{
			if (application.Context.Items[UrlRoutingModule._contextKey] != null)
			{
				return;
			}
			application.Context.Items[UrlRoutingModule._contextKey] = UrlRoutingModule._contextKey;
			application.PostResolveRequestCache += this.OnApplicationPostResolveRequestCache;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00038C88 File Offset: 0x00036E88
		private void OnApplicationPostResolveRequestCache(object sender, EventArgs e)
		{
			HttpApplication httpApplication = (HttpApplication)sender;
			HttpContextBase context = new HttpContextWrapper(httpApplication.Context);
			this.PostResolveRequestCache(context);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00003A85 File Offset: 0x00001C85
		[Obsolete("This method is obsolete. Override the Init method to use the PostMapRequestHandler event.")]
		public virtual void PostMapRequestHandler(HttpContextBase context)
		{
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x00038CB0 File Offset: 0x00036EB0
		public virtual void PostResolveRequestCache(HttpContextBase context)
		{
			RouteData routeData = this.RouteCollection.GetRouteData(context);
			if (routeData == null)
			{
				return;
			}
			IRouteHandler routeHandler = routeData.RouteHandler;
			if (routeHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("UrlRoutingModule_NoRouteHandler"), new object[0]));
			}
			if (routeHandler is StopRoutingHandler)
			{
				return;
			}
			RequestContext requestContext = new RequestContext(context, routeData);
			context.Request.RequestContext = requestContext;
			IHttpHandler httpHandler = routeHandler.GetHttpHandler(requestContext);
			if (httpHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("UrlRoutingModule_NoHttpHandler"), new object[]
				{
					routeHandler.GetType()
				}));
			}
			if (!(httpHandler is UrlAuthFailureHandler))
			{
				context.RemapHandler(httpHandler);
				return;
			}
			if (FormsAuthenticationModule.FormsAuthRequired)
			{
				UrlAuthorizationModule.ReportUrlAuthorizationFailure(HttpContext.Current, this);
				return;
			}
			throw new HttpException(401, SR.GetString("Assess_Denied_Description3"));
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00038D80 File Offset: 0x00036F80
		void IHttpModule.Dispose()
		{
			this.Dispose();
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00038D88 File Offset: 0x00036F88
		void IHttpModule.Init(HttpApplication application)
		{
			this.Init(application);
		}

		// Token: 0x040014E1 RID: 5345
		private static readonly object _contextKey = new object();

		// Token: 0x040014E2 RID: 5346
		private static readonly object _requestDataKey = new object();

		// Token: 0x040014E3 RID: 5347
		private RouteCollection _routeCollection;
	}
}
