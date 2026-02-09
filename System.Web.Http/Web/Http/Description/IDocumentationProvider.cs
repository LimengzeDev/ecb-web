using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Description
{
	// Token: 0x0200002E RID: 46
	public interface IDocumentationProvider
	{
		// Token: 0x060000F6 RID: 246
		string GetDocumentation(HttpActionDescriptor actionDescriptor);

		// Token: 0x060000F7 RID: 247
		string GetDocumentation(HttpParameterDescriptor parameterDescriptor);
	}
}
