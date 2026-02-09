using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000635 RID: 1589
	public sealed class ComplexModelBinder : IModelBinder
	{
		// Token: 0x06004EFB RID: 20219 RVA: 0x00112AA8 File Offset: 0x00110CA8
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext, typeof(ComplexModel), false);
			ComplexModel complexModel = (ComplexModel)bindingContext.Model;
			foreach (ModelMetadata modelMetadata in complexModel.PropertyMetadata)
			{
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = modelMetadata,
					ModelName = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, modelMetadata.PropertyName)
				};
				IModelBinder binder = bindingContext.ModelBinderProviders.GetBinder(modelBindingExecutionContext, modelBindingContext);
				if (binder != null)
				{
					if (binder.BindModel(modelBindingExecutionContext, modelBindingContext))
					{
						complexModel.Results[modelMetadata] = new ComplexModelResult(modelBindingContext.Model, modelBindingContext.ValidationNode);
					}
					else
					{
						complexModel.Results[modelMetadata] = null;
					}
				}
			}
			return true;
		}
	}
}
