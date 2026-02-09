using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;

namespace System.Web.Http.Validation.Validators
{
	// Token: 0x02000109 RID: 265
	public class ValidatableObjectAdapter : ModelValidator
	{
		// Token: 0x0600069E RID: 1694 RVA: 0x00018323 File Offset: 0x00016523
		public ValidatableObjectAdapter(IEnumerable<ModelValidatorProvider> validatorProviders) : base(validatorProviders)
		{
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001832C File Offset: 0x0001652C
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			object model = metadata.Model;
			if (model == null)
			{
				return Enumerable.Empty<ModelValidationResult>();
			}
			IValidatableObject validatableObject = model as IValidatableObject;
			if (validatableObject == null)
			{
				throw Error.InvalidOperation(SRResources.ValidatableObjectAdapter_IncompatibleType, new object[]
				{
					model.GetType()
				});
			}
			ValidationContext validationContext = new ValidationContext(validatableObject, null, null);
			return this.ConvertResults(validatableObject.Validate(validationContext));
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00018678 File Offset: 0x00016878
		private IEnumerable<ModelValidationResult> ConvertResults(IEnumerable<ValidationResult> results)
		{
			foreach (ValidationResult result in results)
			{
				if (result != ValidationResult.Success)
				{
					if (result.MemberNames == null || !result.MemberNames.Any<string>())
					{
						yield return new ModelValidationResult
						{
							Message = result.ErrorMessage
						};
					}
					else
					{
						foreach (string memberName in result.MemberNames)
						{
							yield return new ModelValidationResult
							{
								Message = result.ErrorMessage,
								MemberName = memberName
							};
						}
					}
				}
			}
			yield break;
		}
	}
}
