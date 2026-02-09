using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000626 RID: 1574
	public sealed class MaxLengthAttributeAdapter : DataAnnotationsModelValidator<MaxLengthAttribute>
	{
		// Token: 0x06004ED0 RID: 20176 RVA: 0x001121F2 File Offset: 0x001103F2
		public MaxLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MaxLengthAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x06004ED1 RID: 20177 RVA: 0x001121FD File Offset: 0x001103FD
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
