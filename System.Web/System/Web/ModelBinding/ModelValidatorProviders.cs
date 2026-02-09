using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000662 RID: 1634
	public static class ModelValidatorProviders
	{
		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x001150B3 File Offset: 0x001132B3
		public static ModelValidatorProviderCollection Providers
		{
			get
			{
				return ModelValidatorProviders._providers;
			}
		}

		// Token: 0x04002AB4 RID: 10932
		private static readonly ModelValidatorProviderCollection _providers = new ModelValidatorProviderCollection
		{
			new DataAnnotationsModelValidatorProvider()
		};
	}
}
