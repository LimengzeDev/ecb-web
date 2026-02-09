using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x02000069 RID: 105
	public sealed class CompositeModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x0600023F RID: 575 RVA: 0x000099B8 File Offset: 0x00007BB8
		public CompositeModelBinderProvider()
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000099C0 File Offset: 0x00007BC0
		public CompositeModelBinderProvider(IEnumerable<ModelBinderProvider> providers)
		{
			if (providers == null)
			{
				throw Error.ArgumentNull("providers");
			}
			this._providers = providers.ToArray<ModelBinderProvider>();
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000241 RID: 577 RVA: 0x000099E2 File Offset: 0x00007BE2
		public IEnumerable<ModelBinderProvider> Providers
		{
			get
			{
				return this._providers;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009B3C File Offset: 0x00007D3C
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			ModelBinderProvider[] providers = this._providers;
			IEnumerable<ModelBinderProvider> source = (providers != null) ? ((IEnumerable<ModelBinderProvider>)providers) : configuration.Services.GetModelBinderProviders();
			IEnumerable<IModelBinder> binders = from provider in source
			let binder = provider.GetBinder(configuration, modelType)
			where binder != null
			select binder;
			return new CompositeModelBinder(binders);
		}

		// Token: 0x040000A3 RID: 163
		private ModelBinderProvider[] _providers;
	}
}
