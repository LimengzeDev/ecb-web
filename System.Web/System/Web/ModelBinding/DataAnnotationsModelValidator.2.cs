using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000649 RID: 1609
	public class DataAnnotationsModelValidator<TAttribute> : DataAnnotationsModelValidator where TAttribute : ValidationAttribute
	{
		// Token: 0x06004F8C RID: 20364 RVA: 0x00114241 File Offset: 0x00112441
		public DataAnnotationsModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context, TAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06004F8D RID: 20365 RVA: 0x00114251 File Offset: 0x00112451
		protected new TAttribute Attribute
		{
			get
			{
				return (TAttribute)((object)base.Attribute);
			}
		}
	}
}
