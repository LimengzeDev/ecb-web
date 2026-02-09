using System;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers
{
	// Token: 0x02000106 RID: 262
	public class RequiredMemberModelValidatorProvider : ModelValidatorProvider
	{
		// Token: 0x06000697 RID: 1687 RVA: 0x00018285 File Offset: 0x00016485
		public RequiredMemberModelValidatorProvider(IRequiredMemberSelector requiredMemberSelector)
		{
			this._requiredMemberSelector = requiredMemberSelector;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00018294 File Offset: 0x00016494
		public override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			string propertyName = metadata.PropertyName;
			if (propertyName != null)
			{
				PropertyInfo property = metadata.ContainerType.GetProperty(propertyName);
				if (this._requiredMemberSelector.IsRequiredMember(property))
				{
					return new ModelValidator[]
					{
						new RequiredMemberModelValidator(validatorProviders)
					};
				}
			}
			return new ModelValidator[0];
		}

		// Token: 0x04000200 RID: 512
		private IRequiredMemberSelector _requiredMemberSelector;
	}
}
