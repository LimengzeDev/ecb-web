using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000668 RID: 1640
	public sealed class RequiredAttributeAdapter : DataAnnotationsModelValidator<RequiredAttribute>
	{
		// Token: 0x0600504D RID: 20557 RVA: 0x00115310 File Offset: 0x00113510
		public RequiredAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, RequiredAttribute attribute) : base(metadata, context, attribute)
		{
		}
	}
}
