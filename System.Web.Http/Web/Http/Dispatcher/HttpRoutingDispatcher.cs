using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000022 RID: 34
	public class HttpRoutingDispatcher : HttpMessageHandler
	{
		// Token: 0x060000AF RID: 175 RVA: 0x00004A82 File Offset: 0x00002C82
		public HttpRoutingDispatcher(HttpConfiguration configuration) : this(configuration, new HttpControllerDispatcher(configuration))
		{
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004A91 File Offset: 0x00002C91
		public HttpRoutingDispatcher(HttpConfiguration configuration, HttpMessageHandler defaultHandler)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (defaultHandler == null)
			{
				throw Error.ArgumentNull("defaultHandler");
			}
			this._configuration = configuration;
			this._defaultInvoker = new HttpMessageInvoker(defaultHandler);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004AC8 File Offset: 0x00002CC8
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			IHttpRouteData routeData;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.HttpRouteDataKey, out routeData))
			{
				routeData = this._configuration.Routes.GetRouteData(request);
				if (routeData == null)
				{
					return TaskHelpers.FromResult<HttpResponseMessage>(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, new object[]
					{
						request.RequestUri
					}), SRResources.NoRouteData));
				}
				request.Properties.Add(HttpPropertyKeys.HttpRouteDataKey, routeData);
			}
			HttpRoutingDispatcher.RemoveOptionalRoutingParameters(routeData.Values);
			HttpMessageInvoker httpMessageInvoker;
			if (routeData.Route.Handler != null)
			{
				bool disposeHandler = false;
				httpMessageInvoker = new HttpMessageInvoker(routeData.Route.Handler, disposeHandler);
			}
			else
			{
				httpMessageInvoker = this._defaultInvoker;
			}
			HttpMessageInvoker httpMessageInvoker2 = httpMessageInvoker;
			return httpMessageInvoker2.SendAsync(request, cancellationToken);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004B80 File Offset: 0x00002D80
		private static void RemoveOptionalRoutingParameters(IDictionary<string, object> routeValueDictionary)
		{
			int count = routeValueDictionary.Count;
			int num = 0;
			string[] array = new string[count];
			foreach (KeyValuePair<string, object> keyValuePair in routeValueDictionary)
			{
				if (keyValuePair.Value == RouteParameter.Optional)
				{
					array[num] = keyValuePair.Key;
					num++;
				}
			}
			for (int i = 0; i < num; i++)
			{
				string key = array[i];
				routeValueDictionary.Remove(key);
			}
		}

		// Token: 0x04000023 RID: 35
		private readonly HttpConfiguration _configuration;

		// Token: 0x04000024 RID: 36
		private readonly HttpMessageInvoker _defaultInvoker;
	}
}
