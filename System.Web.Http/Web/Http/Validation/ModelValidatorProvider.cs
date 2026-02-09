using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	// Token: 0x020000FF RID: 255
	public abstract class ModelValidatorProvider
	{
		// Token: 0x0600066D RID: 1645
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders);
	}
}
