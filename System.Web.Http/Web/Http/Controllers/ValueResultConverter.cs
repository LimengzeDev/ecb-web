using System;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200001D RID: 29
	public class ValueResultConverter<T> : IActionResultConverter
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x000049E8 File Offset: 0x00002BE8
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			HttpResponseMessage httpResponseMessage = actionResult as HttpResponseMessage;
			if (httpResponseMessage != null)
			{
				httpResponseMessage.EnsureResponseHasRequest(controllerContext.Request);
				return httpResponseMessage;
			}
			T value = (T)((object)actionResult);
			return controllerContext.Request.CreateResponse(HttpStatusCode.OK, value, controllerContext.Configuration);
		}
	}
}
