using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000636 RID: 1590
	public sealed class ComplexModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004EFD RID: 20221 RVA: 0x00112B7C File Offset: 0x00110D7C
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			return ComplexModelBinderProvider._underlyingProvider.GetBinder(modelBindingExecutionContext, bindingContext);
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x00112B8A File Offset: 0x00110D8A
		private static SimpleModelBinderProvider GetUnderlyingProvider()
		{
			return new SimpleModelBinderProvider(typeof(ComplexModel), new ComplexModelBinder())
			{
				SuppressPrefixCheck = true
			};
		}

		// Token: 0x04002A59 RID: 10841
		private static readonly SimpleModelBinderProvider _underlyingProvider = ComplexModelBinderProvider.GetUnderlyingProvider();
	}
}
