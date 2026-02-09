using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	// Token: 0x0200010A RID: 266
	[SecuritySafeCritical]
	public class DataAnnotationsModelValidator : ModelValidator
	{
		// Token: 0x060006A1 RID: 1697 RVA: 0x0001869C File Offset: 0x0001689C
		public DataAnnotationsModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders, ValidationAttribute attribute) : base(validatorProviders)
		{
			if (attribute == null)
			{
				throw Error.ArgumentNull("attribute");
			}
			this.Attribute = attribute;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x000186BA File Offset: 0x000168BA
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x000186C2 File Offset: 0x000168C2
		protected internal ValidationAttribute Attribute { get; private set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000186CB File Offset: 0x000168CB
		public override bool IsRequired
		{
			[SecuritySafeCritical]
			get
			{
				return this.Attribute is RequiredAttribute;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x000186DB File Offset: 0x000168DB
		internal static ModelValidator Create(IEnumerable<ModelValidatorProvider> validatorProviders, ValidationAttribute attribute)
		{
			return new DataAnnotationsModelValidator(validatorProviders, attribute);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000186E4 File Offset: 0x000168E4
		[SecuritySafeCritical]
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			ValidationContext validationContext = new ValidationContext(container ?? metadata.Model, null, null);
			validationContext.DisplayName = metadata.GetDisplayName();
			ValidationResult validationResult = this.Attribute.GetValidationResult(metadata.Model, validationContext);
			if (validationResult != ValidationResult.Success)
			{
				return new ModelValidationResult[]
				{
					new ModelValidationResult
					{
						Message = validationResult.ErrorMessage
					}
				};
			}
			return new ModelValidationResult[0];
		}
	}
}
