using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x02000018 RID: 24
	public static class HttpClientFactory
	{
		// Token: 0x0600009F RID: 159 RVA: 0x000045F1 File Offset: 0x000027F1
		public static HttpClient Create(params DelegatingHandler[] handlers)
		{
			return HttpClientFactory.Create(new HttpClientHandler(), handlers);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004600 File Offset: 0x00002800
		public static HttpClient Create(HttpMessageHandler innerHandler, params DelegatingHandler[] handlers)
		{
			HttpMessageHandler handler = HttpClientFactory.CreatePipeline(innerHandler, handlers);
			return new HttpClient(handler);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000461C File Offset: 0x0000281C
		public static HttpMessageHandler CreatePipeline(HttpMessageHandler innerHandler, IEnumerable<DelegatingHandler> handlers)
		{
			if (innerHandler == null)
			{
				throw Error.ArgumentNull("innerHandler");
			}
			if (handlers == null)
			{
				return innerHandler;
			}
			HttpMessageHandler httpMessageHandler = innerHandler;
			IEnumerable<DelegatingHandler> enumerable = handlers.Reverse<DelegatingHandler>();
			foreach (DelegatingHandler delegatingHandler in enumerable)
			{
				if (delegatingHandler == null)
				{
					throw Error.Argument("handlers", Resources.DelegatingHandlerArrayContainsNullItem, new object[]
					{
						typeof(DelegatingHandler).Name
					});
				}
				if (delegatingHandler.InnerHandler != null)
				{
					throw Error.Argument("handlers", Resources.DelegatingHandlerArrayHasNonNullInnerHandler, new object[]
					{
						typeof(DelegatingHandler).Name,
						"InnerHandler",
						delegatingHandler.GetType().Name
					});
				}
				delegatingHandler.InnerHandler = httpMessageHandler;
				httpMessageHandler = delegatingHandler;
			}
			return httpMessageHandler;
		}
	}
}
