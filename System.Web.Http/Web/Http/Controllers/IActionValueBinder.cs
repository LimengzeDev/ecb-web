using System;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200005A RID: 90
	public interface IActionValueBinder
	{
		// Token: 0x06000217 RID: 535
		HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor);
	}
}
