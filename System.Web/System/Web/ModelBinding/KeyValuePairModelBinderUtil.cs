using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000673 RID: 1651
	internal static class KeyValuePairModelBinderUtil
	{
		// Token: 0x0600507B RID: 20603 RVA: 0x00115AC4 File Offset: 0x00113CC4
		public static bool TryBindStrongModel<TModel>(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext parentBindingContext, string propertyName, ModelMetadataProvider metadataProvider, out TModel model)
		{
			ModelBindingContext modelBindingContext = new ModelBindingContext(parentBindingContext)
			{
				ModelMetadata = metadataProvider.GetMetadataForType(null, typeof(TModel)),
				ModelName = ModelBinderUtil.CreatePropertyModelName(parentBindingContext.ModelName, propertyName)
			};
			IModelBinder binder = parentBindingContext.ModelBinderProviders.GetBinder(modelBindingExecutionContext, modelBindingContext);
			if (binder != null && binder.BindModel(modelBindingExecutionContext, modelBindingContext))
			{
				object model2 = modelBindingContext.Model;
				model = ModelBinderUtil.CastOrDefault<TModel>(model2);
				parentBindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				return true;
			}
			model = default(TModel);
			return false;
		}
	}
}
