using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000687 RID: 1671
	public class DefaultModelBinder : IModelBinder
	{
		// Token: 0x06005102 RID: 20738 RVA: 0x0011718E File Offset: 0x0011538E
		public DefaultModelBinder()
		{
			this.Providers = ModelBinderProviders.Providers;
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06005103 RID: 20739 RVA: 0x001171A1 File Offset: 0x001153A1
		// (set) Token: 0x06005104 RID: 20740 RVA: 0x001171A9 File Offset: 0x001153A9
		public ModelBinderProviderCollection Providers { get; private set; }

		// Token: 0x06005105 RID: 20741 RVA: 0x001171B4 File Offset: 0x001153B4
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBindingContext modelBindingContext = bindingContext;
			IModelBinder binder = this.Providers.GetBinder(modelBindingExecutionContext, bindingContext);
			if (binder == null && !string.IsNullOrEmpty(bindingContext.ModelName) && bindingContext.ModelMetadata.IsComplexType)
			{
				modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelName = string.Empty,
					ModelMetadata = bindingContext.ModelMetadata
				};
				binder = this.Providers.GetBinder(modelBindingExecutionContext, modelBindingContext);
			}
			if (binder != null)
			{
				bool flag = binder.BindModel(modelBindingExecutionContext, modelBindingContext);
				if (flag)
				{
					modelBindingContext.ValidationNode.Validate(modelBindingExecutionContext, null);
					return true;
				}
			}
			return false;
		}
	}
}
