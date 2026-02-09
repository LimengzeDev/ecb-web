using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x0200006A RID: 106
	public interface IModelBinder
	{
		// Token: 0x06000245 RID: 581
		bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext);
	}
}
