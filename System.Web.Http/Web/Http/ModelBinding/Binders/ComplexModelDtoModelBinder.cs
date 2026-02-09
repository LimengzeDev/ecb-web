using System;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000B3 RID: 179
	public sealed class ComplexModelDtoModelBinder : IModelBinder
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000FF08 File Offset: 0x0000E108
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(ComplexModelDto), false);
			ComplexModelDto complexModelDto = (ComplexModelDto)bindingContext.Model;
			foreach (ModelMetadata modelMetadata in complexModelDto.PropertyMetadata)
			{
				ModelBindingContext modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelMetadata = modelMetadata,
					ModelName = ModelBindingHelper.CreatePropertyModelName(bindingContext.ModelName, modelMetadata.PropertyName)
				};
				if (actionContext.Bind(modelBindingContext))
				{
					complexModelDto.Results[modelMetadata] = new ComplexModelDtoResult(modelBindingContext.Model, modelBindingContext.ValidationNode);
				}
			}
			return true;
		}
	}
}
