using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000086 RID: 134
	public interface IHttpControllerSelector
	{
		// Token: 0x060002CD RID: 717
		HttpControllerDescriptor SelectController(HttpRequestMessage request);

		// Token: 0x060002CE RID: 718
		IDictionary<string, HttpControllerDescriptor> GetControllerMapping();
	}
}
