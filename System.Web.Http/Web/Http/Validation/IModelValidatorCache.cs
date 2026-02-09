using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	// Token: 0x0200001A RID: 26
	internal interface IModelValidatorCache
	{
		// Token: 0x0600009F RID: 159
		IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata);
	}
}
