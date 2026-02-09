using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	// Token: 0x020000FB RID: 251
	public sealed class ModelValidationRequiredMemberSelector : IRequiredMemberSelector
	{
		// Token: 0x0600065C RID: 1628 RVA: 0x00016FEB File Offset: 0x000151EB
		public ModelValidationRequiredMemberSelector(ModelMetadataProvider metadataProvider, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			if (metadataProvider == null)
			{
				throw Error.ArgumentNull("metadataProvider");
			}
			if (validatorProviders == null)
			{
				throw Error.ArgumentNull("validatorProviders");
			}
			this._metadataProvider = metadataProvider;
			this._validatorProviders = validatorProviders.ToList<ModelValidatorProvider>();
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00017030 File Offset: 0x00015230
		public bool IsRequiredMember(MemberInfo member)
		{
			if (member == null)
			{
				throw Error.ArgumentNull("member");
			}
			if (this._validatorProviders == null || !this._validatorProviders.Any<ModelValidatorProvider>())
			{
				return false;
			}
			PropertyInfo propertyInfo = member as PropertyInfo;
			if (propertyInfo == null || propertyInfo.GetGetMethod() == null)
			{
				return false;
			}
			ModelMetadata metadataForProperty = this._metadataProvider.GetMetadataForProperty(() => null, member.DeclaringType, member.Name);
			IEnumerable<ModelValidator> validators = metadataForProperty.GetValidators(this._validatorProviders);
			return validators.Any((ModelValidator validator) => validator.IsRequired);
		}

		// Token: 0x040001F3 RID: 499
		private readonly ModelMetadataProvider _metadataProvider;

		// Token: 0x040001F4 RID: 500
		private readonly List<ModelValidatorProvider> _validatorProviders;
	}
}
