using System;
using System.Net.Http;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200001C RID: 28
	public class ResponseMessageResultConverter : IActionResultConverter
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x0000499C File Offset: 0x00002B9C
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			HttpResponseMessage httpResponseMessage = (HttpResponseMessage)actionResult;
			if (httpResponseMessage == null)
			{
				throw Error.InvalidOperation(SRResources.ResponseMessageResultConverter_NullHttpResponseMessage, new object[0]);
			}
			httpResponseMessage.EnsureResponseHasRequest(controllerContext.Request);
			return httpResponseMessage;
		}
	}
}
