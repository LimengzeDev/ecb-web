using System;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x020000BD RID: 189
	public static class ModelBinderConfig
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00010518 File Offset: 0x0000E718
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00010528 File Offset: 0x0000E728
		public static string ResourceClassKey
		{
			get
			{
				return ModelBinderConfig._resourceClassKey ?? string.Empty;
			}
			set
			{
				ModelBinderConfig._resourceClassKey = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00010530 File Offset: 0x0000E730
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001054F File Offset: 0x0000E74F
		public static ModelBinderErrorMessageProvider TypeConversionErrorMessageProvider
		{
			get
			{
				if (ModelBinderConfig._typeConversionErrorMessageProvider == null)
				{
					ModelBinderConfig._typeConversionErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderConfig.DefaultTypeConversionErrorMessageProvider);
				}
				return ModelBinderConfig._typeConversionErrorMessageProvider;
			}
			set
			{
				ModelBinderConfig._typeConversionErrorMessageProvider = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00010557 File Offset: 0x0000E757
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00010576 File Offset: 0x0000E776
		public static ModelBinderErrorMessageProvider ValueRequiredErrorMessageProvider
		{
			get
			{
				if (ModelBinderConfig._valueRequiredErrorMessageProvider == null)
				{
					ModelBinderConfig._valueRequiredErrorMessageProvider = new ModelBinderErrorMessageProvider(ModelBinderConfig.DefaultValueRequiredErrorMessageProvider);
				}
				return ModelBinderConfig._valueRequiredErrorMessageProvider;
			}
			set
			{
				ModelBinderConfig._valueRequiredErrorMessageProvider = value;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001057E File Offset: 0x0000E77E
		private static string DefaultTypeConversionErrorMessageProvider(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderConfig.GetResourceCommon(actionContext, modelMetadata, incomingValue, new Func<HttpActionContext, string>(ModelBinderConfig.GetValueInvalidResource));
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00010594 File Offset: 0x0000E794
		private static string DefaultValueRequiredErrorMessageProvider(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue)
		{
			return ModelBinderConfig.GetResourceCommon(actionContext, modelMetadata, incomingValue, new Func<HttpActionContext, string>(ModelBinderConfig.GetValueRequiredResource));
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000105AC File Offset: 0x0000E7AC
		private static string GetResourceCommon(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue, Func<HttpActionContext, string> resourceAccessor)
		{
			string displayName = modelMetadata.GetDisplayName();
			string format = resourceAccessor(actionContext);
			return Error.Format(format, new object[]
			{
				incomingValue,
				displayName
			});
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000105DE File Offset: 0x0000E7DE
		private static string GetUserResourceString(HttpActionContext actionContext, string resourceName)
		{
			return ModelBinderConfig.GetUserResourceString(actionContext, resourceName, ModelBinderConfig.ResourceClassKey);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000105EC File Offset: 0x0000E7EC
		internal static string GetUserResourceString(HttpActionContext actionContext, string resourceName, string resourceClassKey)
		{
			return null;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000105EF File Offset: 0x0000E7EF
		private static string GetValueInvalidResource(HttpActionContext actionContext)
		{
			return ModelBinderConfig.GetUserResourceString(actionContext, "PropertyValueInvalid") ?? SRResources.ModelBinderConfig_ValueInvalid;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00010605 File Offset: 0x0000E805
		private static string GetValueRequiredResource(HttpActionContext actionContext)
		{
			return ModelBinderConfig.GetUserResourceString(actionContext, "PropertyValueRequired") ?? SRResources.ModelBinderConfig_ValueRequired;
		}

		// Token: 0x04000151 RID: 337
		private static string _resourceClassKey;

		// Token: 0x04000152 RID: 338
		private static ModelBinderErrorMessageProvider _typeConversionErrorMessageProvider;

		// Token: 0x04000153 RID: 339
		private static ModelBinderErrorMessageProvider _valueRequiredErrorMessageProvider;
	}
}
