using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000667 RID: 1639
	public sealed class RegularExpressionAttributeAdapter : DataAnnotationsModelValidator<RegularExpressionAttribute>
	{
		// Token: 0x0600504B RID: 20555 RVA: 0x001152DA File Offset: 0x001134DA
		public RegularExpressionAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, RegularExpressionAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x0600504C RID: 20556 RVA: 0x001152E5 File Offset: 0x001134E5
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Pattern
			});
		}
	}
}
