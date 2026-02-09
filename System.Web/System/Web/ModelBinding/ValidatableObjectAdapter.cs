using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066C RID: 1644
	public class ValidatableObjectAdapter : ModelValidator
	{
		// Token: 0x06005055 RID: 20565 RVA: 0x00115384 File Offset: 0x00113584
		public ValidatableObjectAdapter(ModelMetadata metadata, ModelBindingExecutionContext context) : base(metadata, context)
		{
		}

		// Token: 0x06005056 RID: 20566 RVA: 0x00115390 File Offset: 0x00113590
		public override IEnumerable<ModelValidationResult> Validate(object container)
		{
			object model = base.Metadata.Model;
			if (model == null)
			{
				return Enumerable.Empty<ModelValidationResult>();
			}
			IValidatableObject validatableObject = model as IValidatableObject;
			if (validatableObject == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("ValidatableObjectAdapter_IncompatibleType"), new object[]
				{
					typeof(IValidatableObject).FullName,
					model.GetType().FullName
				}));
			}
			ValidationContext validationContext = new ValidationContext(validatableObject, null, null);
			return this.ConvertResults(validatableObject.Validate(validationContext));
		}

		// Token: 0x06005057 RID: 20567 RVA: 0x00115412 File Offset: 0x00113612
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
						IEnumerator<string> enumerator2 = null;
					}
				}
				result = null;
			}
			IEnumerator<ValidationResult> enumerator = null;
			yield break;
			yield break;
		}
	}
}
