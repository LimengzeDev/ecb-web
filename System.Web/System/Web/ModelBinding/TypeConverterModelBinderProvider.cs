using System;
using System.ComponentModel;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068B RID: 1675
	public sealed class TypeConverterModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06005116 RID: 20758 RVA: 0x00117484 File Offset: 0x00115684
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName, !bindingContext.ValidateRequest) == null)
			{
				return null;
			}
			if (!TypeDescriptor.GetConverter(bindingContext.ModelType).CanConvertFrom(typeof(string)))
			{
				return null;
			}
			return new TypeConverterModelBinder();
		}
	}
}
