using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000675 RID: 1653
	public static class ModelBinderErrorMessageProviders
	{
		// Token: 0x1700172D RID: 5933
		// (get) Token: 0x06005080 RID: 20608 RVA: 0x00115BDA File Offset: 0x00113DDA
		// (set) Token: 0x06005081 RID: 20609 RVA: 0x00115BF9 File Offset: 0x00113DF9
		public static ModelBinderErrorMessageProvider TypeConversionErrorMessageProvider
		{
			get
			{
				if (ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider == null)
				{
					ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderErrorMessageProviders.DefaultTypeConversionErrorMessageProvider);
				}
				return ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider;
			}
			set
			{
				ModelBinderErrorMessageProviders._typeConversionErrorMessageProvider = value;
			}
		}

		// Token: 0x1700172E RID: 5934
		// (get) Token: 0x06005082 RID: 20610 RVA: 0x00115C01 File Offset: 0x00113E01
		// (set) Token: 0x06005083 RID: 20611 RVA: 0x00115C20 File Offset: 0x00113E20
		public static ModelBinderErrorMessageProvider ValueRequiredErrorMessageProvider
		{
			get
			{
				if (ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider == null)
				{
					ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderErrorMessageProviders.DefaultValueRequiredErrorMessageProvider);
				}
				return ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider;
			}
			set
			{
				ModelBinderErrorMessageProviders._valueRequiredErrorMessageProvider = value;
			}
		}

		// Token: 0x06005084 RID: 20612 RVA: 0x00115C28 File Offset: 0x00113E28
		private static string DefaultTypeConversionErrorMessageProvider(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderErrorMessageProviders.GetResourceCommon(modelBindingExecutionContext, modelMetadata, incomingValue, new Func<ModelBindingExecutionContext, string>(ModelBinderErrorMessageProviders.GetValueInvalidResource));
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x00115C3E File Offset: 0x00113E3E
		private static string DefaultValueRequiredErrorMessageProvider(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderErrorMessageProviders.GetResourceCommon(modelBindingExecutionContext, modelMetadata, incomingValue, new Func<ModelBindingExecutionContext, string>(ModelBinderErrorMessageProviders.GetValueRequiredResource));
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x00115C54 File Offset: 0x00113E54
		private static string GetResourceCommon(ModelBindingExecutionContext modelBindingExecutionContext, ModelMetadata modelMetadata, object incomingValue, Func<ModelBindingExecutionContext, string> resourceAccessor)
		{
			string displayName = modelMetadata.GetDisplayName();
			string format = resourceAccessor(modelBindingExecutionContext);
			return string.Format(CultureInfo.CurrentCulture, format, new object[]
			{
				incomingValue,
				displayName
			});
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x00115C8B File Offset: 0x00113E8B
		private static string GetUserResourceString(ModelBindingExecutionContext modelBindingExecutionContext, string resourceName)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, resourceName, string.Empty);
		}

		// Token: 0x06005088 RID: 20616 RVA: 0x00115C99 File Offset: 0x00113E99
		internal static string GetUserResourceString(ModelBindingExecutionContext modelBindingExecutionContext, string resourceName, string resourceClassKey)
		{
			if (string.IsNullOrEmpty(resourceClassKey) || modelBindingExecutionContext == null || modelBindingExecutionContext.HttpContext == null)
			{
				return null;
			}
			return modelBindingExecutionContext.HttpContext.GetGlobalResourceObject(resourceClassKey, resourceName, CultureInfo.CurrentUICulture) as string;
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x00115CC7 File Offset: 0x00113EC7
		private static string GetValueInvalidResource(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, "PropertyValueInvalid") ?? SR.GetString("ModelBinderConfig_ValueInvalid");
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x00115CE2 File Offset: 0x00113EE2
		private static string GetValueRequiredResource(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			return ModelBinderErrorMessageProviders.GetUserResourceString(modelBindingExecutionContext, "PropertyValueRequired") ?? SR.GetString("ModelBinderConfig_ValueRequired");
		}

		// Token: 0x04002AC4 RID: 10948
		private static ModelBinderErrorMessageProvider _typeConversionErrorMessageProvider;

		// Token: 0x04002AC5 RID: 10949
		private static ModelBinderErrorMessageProvider _valueRequiredErrorMessageProvider;
	}
}
