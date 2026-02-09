using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Validation;
using System.Web.Http.Validation.Providers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000036 RID: 54
	public static class FormDataCollectionExtensions
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00005D00 File Offset: 0x00003F00
		internal static string NormalizeJQueryToMvc(string key)
		{
			if (key == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = null;
			int num = 0;
			for (;;)
			{
				int num2 = key.IndexOf('[', num);
				if (num2 < 0)
				{
					break;
				}
				stringBuilder = (stringBuilder ?? new StringBuilder());
				stringBuilder.Append(key, num, num2 - num);
				int num3 = key.IndexOf(']', num2);
				if (num3 == -1)
				{
					goto Block_6;
				}
				if (num3 != num2 + 1)
				{
					if (char.IsDigit(key[num2 + 1]))
					{
						stringBuilder.Append(key, num2, num3 - num2 + 1);
					}
					else
					{
						stringBuilder.Append('.');
						stringBuilder.Append(key, num2 + 1, num3 - num2 - 1);
					}
				}
				num = num3 + 1;
				if (num >= key.Length)
				{
					goto IL_CB;
				}
			}
			if (num == 0)
			{
				return key;
			}
			stringBuilder = (stringBuilder ?? new StringBuilder());
			stringBuilder.Append(key, num, key.Length - num);
			goto IL_CB;
			Block_6:
			throw Error.Argument("key", SRResources.JQuerySyntaxMissingClosingBracket, new object[0]);
			IL_CB:
			return stringBuilder.ToString();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005FEC File Offset: 0x000041EC
		internal static IEnumerable<KeyValuePair<string, string>> GetJQueryNameValuePairs(this FormDataCollection formData)
		{
			if (formData == null)
			{
				throw Error.ArgumentNull("formData");
			}
			int count = 0;
			foreach (KeyValuePair<string, string> kv in formData)
			{
				FormDataCollectionExtensions.ThrowIfMaxHttpCollectionKeysExceeded(count);
				KeyValuePair<string, string> keyValuePair = kv;
				string key = FormDataCollectionExtensions.NormalizeJQueryToMvc(keyValuePair.Key);
				KeyValuePair<string, string> keyValuePair2 = kv;
				string value = keyValuePair2.Value ?? string.Empty;
				yield return new KeyValuePair<string, string>(key, value);
				count++;
			}
			yield break;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000600C File Offset: 0x0000420C
		private static void ThrowIfMaxHttpCollectionKeysExceeded(int count)
		{
			if (count >= MediaTypeFormatter.MaxHttpCollectionKeys)
			{
				throw Error.InvalidOperation(SRResources.MaxHttpCollectionKeyLimitReached, new object[]
				{
					MediaTypeFormatter.MaxHttpCollectionKeys,
					typeof(MediaTypeFormatter)
				});
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006050 File Offset: 0x00004250
		internal static IValueProvider GetJQueryValueProvider(this FormDataCollection formData)
		{
			if (formData == null)
			{
				throw Error.ArgumentNull("formData");
			}
			IEnumerable<KeyValuePair<string, string>> jqueryNameValuePairs = formData.GetJQueryNameValuePairs();
			return new NameValuePairsValueProvider(jqueryNameValuePairs, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000607D File Offset: 0x0000427D
		public static T ReadAs<T>(this FormDataCollection formData)
		{
			return (T)((object)formData.ReadAs(typeof(T)));
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006094 File Offset: 0x00004294
		public static object ReadAs(this FormDataCollection formData, Type type)
		{
			IRequiredMemberSelector requiredMemberSelector = null;
			IFormatterLogger formatterLogger = null;
			return formData.ReadAs(type, string.Empty, requiredMemberSelector, formatterLogger);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000060B3 File Offset: 0x000042B3
		public static T ReadAs<T>(this FormDataCollection formData, string modelName, IRequiredMemberSelector requiredMemberSelector, IFormatterLogger formatterLogger)
		{
			return (T)((object)formData.ReadAs(typeof(T), modelName, requiredMemberSelector, formatterLogger));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000060D0 File Offset: 0x000042D0
		public static object ReadAs(this FormDataCollection formData, Type type, string modelName, IRequiredMemberSelector requiredMemberSelector, IFormatterLogger formatterLogger)
		{
			if (formData == null)
			{
				throw Error.ArgumentNull("formData");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (modelName == null)
			{
				modelName = string.Empty;
			}
			object result;
			using (HttpConfiguration httpConfiguration = new HttpConfiguration())
			{
				bool flag = requiredMemberSelector != null && formatterLogger != null;
				if (flag)
				{
					httpConfiguration.Services.Replace(typeof(ModelValidatorProvider), new RequiredMemberModelValidatorProvider(requiredMemberSelector));
				}
				HttpActionContext httpActionContext = FormDataCollectionExtensions.CreateActionContextForModelBinding(httpConfiguration);
				IValueProvider jqueryValueProvider = formData.GetJQueryValueProvider();
				ModelBindingContext modelBindingContext = FormDataCollectionExtensions.CreateModelBindingContext(httpActionContext, modelName, type, jqueryValueProvider);
				ModelBinderProvider modelBinderProvider = FormDataCollectionExtensions.CreateModelBindingProvider(httpActionContext);
				IModelBinder binder = modelBinderProvider.GetBinder(httpConfiguration, type);
				bool flag2 = binder.BindModel(httpActionContext, modelBindingContext);
				if (formatterLogger != null)
				{
					foreach (KeyValuePair<string, ModelState> keyValuePair in httpActionContext.ModelState)
					{
						foreach (ModelError modelError in keyValuePair.Value.Errors)
						{
							if (modelError.Exception != null)
							{
								formatterLogger.LogError(keyValuePair.Key, modelError.Exception);
							}
							else
							{
								formatterLogger.LogError(keyValuePair.Key, modelError.ErrorMessage);
							}
						}
					}
				}
				if (flag2)
				{
					result = modelBindingContext.Model;
				}
				else
				{
					result = MediaTypeFormatter.GetDefaultValueForType(type);
				}
			}
			return result;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006288 File Offset: 0x00004488
		private static ModelBinderProvider CreateModelBindingProvider(HttpActionContext actionContext)
		{
			ServicesContainer services = actionContext.ControllerContext.Configuration.Services;
			IEnumerable<ModelBinderProvider> modelBinderProviders = services.GetModelBinderProviders();
			return new CompositeModelBinderProvider(modelBinderProviders);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000062B8 File Offset: 0x000044B8
		private static ModelBindingContext CreateModelBindingContext(HttpActionContext actionContext, string modelName, Type type, IValueProvider vp)
		{
			ServicesContainer services = actionContext.ControllerContext.Configuration.Services;
			ModelMetadataProvider modelMetadataProvider = services.GetModelMetadataProvider();
			return new ModelBindingContext
			{
				ModelName = modelName,
				FallbackToEmptyPrefix = false,
				ModelMetadata = modelMetadataProvider.GetMetadataForType(null, type),
				ModelState = actionContext.ModelState,
				ValueProvider = vp
			};
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006318 File Offset: 0x00004518
		private static HttpActionContext CreateActionContextForModelBinding(HttpConfiguration config)
		{
			HttpControllerContext httpControllerContext = new HttpControllerContext
			{
				Configuration = config
			};
			httpControllerContext.ControllerDescriptor = new HttpControllerDescriptor(config);
			return new HttpActionContext
			{
				ControllerContext = httpControllerContext
			};
		}
	}
}
