using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000669 RID: 1641
	public sealed class StringLengthAttributeAdapter : DataAnnotationsModelValidator<StringLengthAttribute>
	{
		// Token: 0x0600504E RID: 20558 RVA: 0x0011531B File Offset: 0x0011351B
		public StringLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, StringLengthAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x0600504F RID: 20559 RVA: 0x00115328 File Offset: 0x00113528
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.MinimumLength,
				base.Attribute.MaximumLength
			});
		}
	}
}
