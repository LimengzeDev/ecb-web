using System;
using System.Net.Http;

namespace System.Web.Http.WebHost.Routing
{
	// Token: 0x02000013 RID: 19
	internal static class HttpContextBaseExtensions
	{
		// Token: 0x0600007C RID: 124 RVA: 0x0000447B File Offset: 0x0000267B
		public static HttpRequestMessage GetHttpRequestMessage(this HttpContextBase context)
		{
			if (context == null)
			{
				throw Error.ArgumentNull("context");
			}
			if (!context.Items.Contains(HttpContextBaseExtensions.HttpRequestMessageKey))
			{
				return null;
			}
			return context.Items[HttpContextBaseExtensions.HttpRequestMessageKey] as HttpRequestMessage;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000044B4 File Offset: 0x000026B4
		public static void SetHttpRequestMessage(this HttpContextBase context, HttpRequestMessage request)
		{
			context.Items.Add(HttpContextBaseExtensions.HttpRequestMessageKey, request);
		}

		// Token: 0x04000012 RID: 18
		internal static readonly string HttpRequestMessageKey = "MS_HttpRequestMessage";
	}
}
