using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Validation
{
	// Token: 0x020000FD RID: 253
	public abstract class ModelValidator
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x00017129 File Offset: 0x00015329
		protected ModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			if (validatorProviders == null)
			{
				throw Error.ArgumentNull("validatorProviders");
			}
			this.ValidatorProviders = validatorProviders;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00017146 File Offset: 0x00015346
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001714E File Offset: 0x0001534E
		protected internal IEnumerable<ModelValidatorProvider> ValidatorProviders { get; private set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00017157 File Offset: 0x00015357
		public virtual bool IsRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001715A File Offset: 0x0001535A
		public static ModelValidator GetModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			return new ModelValidator.CompositeModelValidator(validatorProviders);
		}

		// Token: 0x0600066A RID: 1642
		public abstract IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container);

		// Token: 0x020000FE RID: 254
		private class CompositeModelValidator : ModelValidator
		{
			// Token: 0x0600066B RID: 1643 RVA: 0x00017162 File Offset: 0x00015362
			public CompositeModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders) : base(validatorProviders)
			{
			}

			// Token: 0x0600066C RID: 1644 RVA: 0x0001762C File Offset: 0x0001582C
			public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
			{
				bool propertiesValid = true;
				foreach (ModelMetadata propertyMetadata in metadata.Properties)
				{
					foreach (ModelValidator propertyValidator in propertyMetadata.GetValidators(base.ValidatorProviders))
					{
						foreach (ModelValidationResult propertyResult in propertyValidator.Validate(metadata, container))
						{
							propertiesValid = false;
							yield return new ModelValidationResult
							{
								MemberName = ModelBindingHelper.CreatePropertyModelName(propertyMetadata.PropertyName, propertyResult.MemberName),
								Message = propertyResult.Message
							};
						}
					}
				}
				if (propertiesValid)
				{
					foreach (ModelValidator typeValidator in metadata.GetValidators(base.ValidatorProviders))
					{
						foreach (ModelValidationResult typeResult in typeValidator.Validate(metadata, container))
						{
							yield return typeResult;
						}
					}
				}
				yield break;
			}
		}
	}
}
