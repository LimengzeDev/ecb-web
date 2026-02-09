using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000097 RID: 151
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpActionContextExtensions
	{
		// Token: 0x06000335 RID: 821 RVA: 0x0000CC3D File Offset: 0x0000AE3D
		public static ModelMetadataProvider GetMetadataProvider(this HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			return actionContext.ControllerContext.Configuration.Services.GetModelMetadataProvider();
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000CC62 File Offset: 0x0000AE62
		public static IEnumerable<ModelValidatorProvider> GetValidatorProviders(this HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			return actionContext.ControllerContext.Configuration.Services.GetModelValidatorProviders();
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000CC88 File Offset: 0x0000AE88
		public static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			IModelValidatorCache validatorCache = actionContext.GetValidatorCache();
			return actionContext.GetValidators(metadata, validatorCache);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000CCB2 File Offset: 0x0000AEB2
		internal static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata, IModelValidatorCache validatorCache)
		{
			if (validatorCache == null)
			{
				return metadata.GetValidators(actionContext.GetValidatorProviders());
			}
			return validatorCache.GetValidators(metadata);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000CCCC File Offset: 0x0000AECC
		internal static IModelValidatorCache GetValidatorCache(this HttpActionContext actionContext)
		{
			HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
			return configuration.Services.GetModelValidatorCache();
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		public static bool TryBindStrongModel<TModel>(this HttpActionContext actionContext, ModelBindingContext parentBindingContext, string propertyName, ModelMetadataProvider metadataProvider, out TModel model)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			ModelBindingContext modelBindingContext = new ModelBindingContext(parentBindingContext)
			{
				ModelMetadata = metadataProvider.GetMetadataForType(null, typeof(TModel)),
				ModelName = ModelBindingHelper.CreatePropertyModelName(parentBindingContext.ModelName, propertyName)
			};
			if (actionContext.Bind(modelBindingContext))
			{
				object model2 = modelBindingContext.Model;
				model = ModelBindingHelper.CastOrDefault<TModel>(model2);
				parentBindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				return true;
			}
			model = default(TModel);
			return false;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000CD98 File Offset: 0x0000AF98
		public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			Type modelType = bindingContext.ModelType;
			HttpConfiguration config = actionContext.ControllerContext.Configuration;
			IEnumerable<IModelBinder> binders = from provider in config.Services.GetModelBinderProviders()
			select provider.GetBinder(config, modelType);
			return actionContext.Bind(bindingContext, binders);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
		public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<IModelBinder> binders)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (bindingContext == null)
			{
				throw Error.ArgumentNull("bindingContext");
			}
			EnsureStackHelper.EnsureStack();
			Type modelType = bindingContext.ModelType;
			HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
			ModelBinderProvider modelBinderProvider;
			if (ModelBindingHelper.TryGetProviderFromAttributes(modelType, out modelBinderProvider))
			{
				IModelBinder binder = modelBinderProvider.GetBinder(configuration, modelType);
				if (binder != null)
				{
					return binder.BindModel(actionContext, bindingContext);
				}
			}
			foreach (IModelBinder modelBinder in binders)
			{
				if (modelBinder != null && modelBinder.BindModel(actionContext, bindingContext))
				{
					return true;
				}
			}
			return false;
		}
	}
}
