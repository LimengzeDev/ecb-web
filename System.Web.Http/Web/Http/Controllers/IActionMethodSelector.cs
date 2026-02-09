using System;
using System.Reflection;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200004C RID: 76
	internal interface IActionMethodSelector
	{
		// Token: 0x060001C2 RID: 450
		bool IsValidForRequest(HttpControllerContext controllerContext, MethodInfo methodInfo);
	}
}
