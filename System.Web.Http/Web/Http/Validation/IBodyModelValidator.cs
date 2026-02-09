using System;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	// Token: 0x020000E9 RID: 233
	public interface IBodyModelValidator
	{
		// Token: 0x060005EB RID: 1515
		bool Validate(object model, Type type, ModelMetadataProvider metadataProvider, HttpActionContext actionContext, string keyPrefix);
	}
}
