using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063B RID: 1595
	public sealed class DictionaryModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004F1B RID: 20251 RVA: 0x00112D94 File Offset: 0x00110F94
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return CollectionModelBinderUtil.GetGenericBinder(typeof(IDictionary<, >), typeof(Dictionary<, >), typeof(DictionaryModelBinder<, >), bindingContext.ModelMetadata);
			}
			return null;
		}
	}
}
