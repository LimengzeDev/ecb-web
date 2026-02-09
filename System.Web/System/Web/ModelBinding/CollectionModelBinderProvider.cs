using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000631 RID: 1585
	public sealed class CollectionModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004EE6 RID: 20198 RVA: 0x00112508 File Offset: 0x00110708
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return CollectionModelBinderUtil.GetGenericBinder(typeof(ICollection<>), typeof(List<>), typeof(CollectionModelBinder<>), bindingContext.ModelMetadata);
			}
			return null;
		}
	}
}
