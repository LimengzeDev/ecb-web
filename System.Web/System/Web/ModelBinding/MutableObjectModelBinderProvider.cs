using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000680 RID: 1664
	public sealed class MutableObjectModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x060050E4 RID: 20708 RVA: 0x00116E7D File Offset: 0x0011507D
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (!bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return null;
			}
			if (bindingContext.ModelType == typeof(ComplexModel))
			{
				return null;
			}
			return new MutableObjectModelBinder();
		}
	}
}
