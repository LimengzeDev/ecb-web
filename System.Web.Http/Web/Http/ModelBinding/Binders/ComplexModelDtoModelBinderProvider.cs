using System;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000B4 RID: 180
	public sealed class ComplexModelDtoModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return ComplexModelDtoModelBinderProvider._underlyingProvider.GetBinder(configuration, modelType);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		private static SimpleModelBinderProvider GetUnderlyingProvider()
		{
			return new SimpleModelBinderProvider(typeof(ComplexModelDto), new ComplexModelDtoModelBinder())
			{
				SuppressPrefixCheck = true
			};
		}

		// Token: 0x04000140 RID: 320
		private static readonly SimpleModelBinderProvider _underlyingProvider = ComplexModelDtoModelBinderProvider.GetUnderlyingProvider();
	}
}
