using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000672 RID: 1650
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06005079 RID: 20601 RVA: 0x00115A50 File Offset: 0x00113C50
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			string prefix = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "key");
			string prefix2 = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "value");
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(prefix) && bindingContext.UnvalidatedValueProvider.ContainsPrefix(prefix2))
			{
				return ModelBinderUtil.GetPossibleBinderInstance(bindingContext.ModelType, typeof(KeyValuePair<, >), typeof(KeyValuePairModelBinder<, >));
			}
			return null;
		}
	}
}
