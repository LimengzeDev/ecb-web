using System;
using System.Collections.ObjectModel;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000013 RID: 19
	internal interface IActionHttpMethodProvider
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600007B RID: 123
		Collection<HttpMethod> HttpMethods { get; }
	}
}
