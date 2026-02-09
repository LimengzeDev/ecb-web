using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	// Token: 0x02000107 RID: 263
	public class ErrorModelValidator : ModelValidator
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x000182DE File Offset: 0x000164DE
		public ErrorModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders, string errorMessage) : base(validatorProviders)
		{
			if (errorMessage == null)
			{
				throw Error.ArgumentNull("errorMessage");
			}
			this._errorMessage = errorMessage;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000182FC File Offset: 0x000164FC
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			throw Error.InvalidOperation(this._errorMessage, new object[0]);
		}

		// Token: 0x04000201 RID: 513
		private string _errorMessage;
	}
}
