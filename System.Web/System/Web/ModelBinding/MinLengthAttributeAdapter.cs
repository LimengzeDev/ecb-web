using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000627 RID: 1575
	public sealed class MinLengthAttributeAdapter : DataAnnotationsModelValidator<MinLengthAttribute>
	{
		// Token: 0x06004ED2 RID: 20178 RVA: 0x0011222D File Offset: 0x0011042D
		public MinLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MinLengthAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x06004ED3 RID: 20179 RVA: 0x00112238 File Offset: 0x00110438
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Length
			});
		}
	}
}
