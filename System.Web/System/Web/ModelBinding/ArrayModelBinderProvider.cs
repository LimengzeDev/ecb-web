using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062A RID: 1578
	public sealed class ArrayModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004ED8 RID: 20184 RVA: 0x00112388 File Offset: 0x00110588
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (!bindingContext.ModelMetadata.IsReadOnly && bindingContext.ModelType.IsArray && bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				Type elementType = bindingContext.ModelType.GetElementType();
				return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(new Type[]
				{
					elementType
				}));
			}
			return null;
		}
	}
}
