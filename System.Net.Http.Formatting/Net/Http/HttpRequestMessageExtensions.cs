using System;
using System.ComponentModel;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200002C RID: 44
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRequestMessageExtensions
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00006804 File Offset: 0x00004A04
		public static HttpResponseMessage CreateResponse(this HttpRequestMessage request, HttpStatusCode statusCode)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return new HttpResponseMessage
			{
				StatusCode = statusCode,
				RequestMessage = request
			};
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006834 File Offset: 0x00004A34
		public static HttpResponseMessage CreateResponse(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return new HttpResponseMessage
			{
				RequestMessage = request
			};
		}
	}
}
