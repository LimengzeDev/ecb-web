using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200067A RID: 1658
	public static class ModelBinderProviders
	{
		// Token: 0x17001730 RID: 5936
		// (get) Token: 0x060050A3 RID: 20643 RVA: 0x00116025 File Offset: 0x00114225
		public static ModelBinderProviderCollection Providers
		{
			get
			{
				return ModelBinderProviders._providers;
			}
		}

		// Token: 0x060050A4 RID: 20644 RVA: 0x0011602C File Offset: 0x0011422C
		private static ModelBinderProviderCollection CreateDefaultCollection()
		{
			return new ModelBinderProviderCollection
			{
				new TypeMatchModelBinderProvider(),
				new BinaryDataModelBinderProvider(),
				new KeyValuePairModelBinderProvider(),
				new ComplexModelBinderProvider(),
				new ArrayModelBinderProvider(),
				new DictionaryModelBinderProvider(),
				new CollectionModelBinderProvider(),
				new TypeConverterModelBinderProvider(),
				new MutableObjectModelBinderProvider()
			};
		}

		// Token: 0x04002AC7 RID: 10951
		private static readonly ModelBinderProviderCollection _providers = ModelBinderProviders.CreateDefaultCollection();
	}
}
