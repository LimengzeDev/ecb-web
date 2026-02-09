using System;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200001E RID: 30
	public class VoidResultConverter : IActionResultConverter
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00004A41 File Offset: 0x00002C41
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			return controllerContext.Request.CreateResponse(HttpStatusCode.NoContent);
		}
	}
}
