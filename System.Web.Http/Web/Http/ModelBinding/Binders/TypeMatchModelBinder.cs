using System;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000F9 RID: 249
	public sealed class TypeMatchModelBinder : IModelBinder
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00016F40 File Offset: 0x00015140
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ValueProviderResult compatibleValueProviderResult = TypeMatchModelBinder.GetCompatibleValueProviderResult(bindingContext);
			if (compatibleValueProviderResult == null)
			{
				return false;
			}
			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, compatibleValueProviderResult);
			object rawValue = compatibleValueProviderResult.RawValue;
			ModelBindingHelper.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref rawValue);
			bindingContext.Model = rawValue;
			return true;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00016F88 File Offset: 0x00015188
		internal static ValueProviderResult GetCompatibleValueProviderResult(ModelBindingContext bindingContext)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
			if (value == null)
			{
				return null;
			}
			if (!TypeHelper.IsCompatibleObject(bindingContext.ModelType, value.RawValue))
			{
				return null;
			}
			return value;
		}
	}
}
