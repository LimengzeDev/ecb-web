using System;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000017 RID: 23
	public interface IActionResultConverter
	{
		// Token: 0x06000092 RID: 146
		HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult);
	}
}
