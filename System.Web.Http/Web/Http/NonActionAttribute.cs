using System;
using System.Reflection;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000082 RID: 130
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class NonActionAttribute : Attribute, IActionMethodSelector
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000B978 File Offset: 0x00009B78
		bool IActionMethodSelector.IsValidForRequest(HttpControllerContext controllerContext, MethodInfo methodInfo)
		{
			return false;
		}
	}
}
