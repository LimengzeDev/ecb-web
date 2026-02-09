using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	// Token: 0x02000108 RID: 264
	public class RequiredMemberModelValidator : ModelValidator
	{
		// Token: 0x0600069B RID: 1691 RVA: 0x0001830F File Offset: 0x0001650F
		public RequiredMemberModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders) : base(validatorProviders)
		{
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00018318 File Offset: 0x00016518
		public override bool IsRequired
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001831B File Offset: 0x0001651B
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			return new ModelValidationResult[0];
		}
	}
}
