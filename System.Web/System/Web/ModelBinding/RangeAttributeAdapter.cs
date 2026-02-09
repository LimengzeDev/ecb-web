using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000666 RID: 1638
	public sealed class RangeAttributeAdapter : DataAnnotationsModelValidator<RangeAttribute>
	{
		// Token: 0x06005049 RID: 20553 RVA: 0x00115296 File Offset: 0x00113496
		public RangeAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, RangeAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x0600504A RID: 20554 RVA: 0x001152A1 File Offset: 0x001134A1
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Minimum,
				base.Attribute.Maximum
			});
		}
	}
}
