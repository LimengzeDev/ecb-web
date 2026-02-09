using System;
using System.Net.Http;
using System.Web.Http.Dispatcher;
using System.Web.Http.Hosting;
using System.Web.Http.WebHost;
using System.Web.Http.WebHost.Routing;
using System.Web.Routing;

namespace System.Web.Http
{
	// Token: 0x02000019 RID: 25
	public static class GlobalConfiguration
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004BB6 File Offset: 0x00002DB6
		public static HttpConfiguration Configuration
		{
			get
			{
				return GlobalConfiguration._configuration.Value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004BC2 File Offset: 0x00002DC2
		public static HttpMessageHandler DefaultHandler
		{
			get
			{
				return GlobalConfiguration._defaultHandler.Value;
			}
		}

		// Token: 0x0400001C RID: 28
		private static Lazy<HttpConfiguration> _configuration = new Lazy<HttpConfiguration>(delegate()
		{
			HttpConfiguration httpConfiguration = new HttpConfiguration(new HostedHttpRouteCollection(RouteTable.Routes));
			httpConfiguration.Services.Replace(typeof(IAssembliesResolver), new WebHostAssembliesResolver());
			httpConfiguration.Services.Replace(typeof(IHttpControllerTypeResolver), new WebHostHttpControllerTypeResolver());
			httpConfiguration.Services.Replace(typeof(IHostBufferPolicySelector), new WebHostBufferPolicySelector());
			return httpConfiguration;
		});

		// Token: 0x0400001D RID: 29
		private static Lazy<HttpMessageHandler> _defaultHandler = new Lazy<HttpMessageHandler>(() => new HttpRoutingDispatcher(GlobalConfiguration._configuration.Value));
	}
}
