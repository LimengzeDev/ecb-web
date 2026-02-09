using System;
using System.Linq;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200005C RID: 92
	public interface IHttpActionSelector
	{
		// Token: 0x06000220 RID: 544
		HttpActionDescriptor SelectAction(HttpControllerContext controllerContext);

		// Token: 0x06000221 RID: 545
		ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor);
	}
}
