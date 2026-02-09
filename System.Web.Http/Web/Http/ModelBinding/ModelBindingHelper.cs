using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000098 RID: 152
	internal static class ModelBindingHelper
	{
		// Token: 0x0600033D RID: 829 RVA: 0x0000CEA8 File Offset: 0x0000B0A8
		internal static TModel CastOrDefault<TModel>(object model)
		{
			if (!(model is TModel))
			{
				return default(TModel);
			}
			return (TModel)((object)model);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000CECD File Offset: 0x0000B0CD
		internal static string CreateIndexModelName(string parentName, int index)
		{
			return ModelBindingHelper.CreateIndexModelName(parentName, index.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000CEE1 File Offset: 0x0000B0E1
		internal static string CreateIndexModelName(string parentName, string index)
		{
			if (parentName.Length != 0)
			{
				return parentName + "[" + index + "]";
			}
			return "[" + index + "]";
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000CF0D File Offset: 0x0000B10D
		internal static string CreatePropertyModelName(string prefix, string propertyName)
		{
			if (string.IsNullOrEmpty(prefix))
			{
				return propertyName ?? string.Empty;
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				return prefix ?? string.Empty;
			}
			return prefix + "." + propertyName;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000CF41 File Offset: 0x0000B141
		internal static string ConcatenateKeys(string prefix, string suffix)
		{
			if (string.IsNullOrEmpty(suffix))
			{
				return prefix;
			}
			if (!suffix.StartsWith("[", StringComparison.Ordinal))
			{
				return prefix + "." + suffix;
			}
			return prefix + suffix;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000CF70 File Offset: 0x0000B170
		internal static IModelBinder GetPossibleBinderInstance(Type closedModelType, Type openModelType, Type openBinderType)
		{
			Type[] typeArgumentsIfMatch = TypeHelper.GetTypeArgumentsIfMatch(closedModelType, openModelType);
			if (typeArgumentsIfMatch == null)
			{
				return null;
			}
			return (IModelBinder)Activator.CreateInstance(openBinderType.MakeGenericType(typeArgumentsIfMatch));
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000CF9C File Offset: 0x0000B19C
		internal static object[] RawValueToObjectArray(object rawValue)
		{
			if (rawValue is string)
			{
				return new object[]
				{
					rawValue
				};
			}
			object[] array = rawValue as object[];
			if (array != null)
			{
				return array;
			}
			IEnumerable enumerable = rawValue as IEnumerable;
			if (enumerable != null)
			{
				return enumerable.Cast<object>().ToArray<object>();
			}
			return new object[]
			{
				rawValue
			};
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		internal static void ReplaceEmptyStringWithNull(ModelMetadata modelMetadata, ref object model)
		{
			if (model is string && modelMetadata.ConvertEmptyStringToNull && string.IsNullOrWhiteSpace(model as string))
			{
				model = null;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000D010 File Offset: 0x0000B210
		internal static bool IsModelBinderFor<TProvider, TBinder>(ModelBinderAttribute modelBinderAttribute)
		{
			Type binderType = modelBinderAttribute.BinderType;
			return binderType != null && (typeof(TProvider).IsAssignableFrom(binderType) || typeof(TBinder).IsAssignableFrom(binderType));
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000D054 File Offset: 0x0000B254
		internal static bool TryGetProviderFromAttribute(Type modelType, ModelBinderAttribute modelBinderAttribute, out ModelBinderProvider provider)
		{
			if (modelBinderAttribute.BinderType == null)
			{
				provider = null;
				return false;
			}
			if (typeof(ModelBinderProvider).IsAssignableFrom(modelBinderAttribute.BinderType))
			{
				provider = (ModelBinderProvider)Activator.CreateInstance(modelBinderAttribute.BinderType);
			}
			else
			{
				if (!typeof(IModelBinder).IsAssignableFrom(modelBinderAttribute.BinderType))
				{
					throw Error.InvalidOperation(SRResources.ModelBinderProviderCollection_InvalidBinderType, new object[]
					{
						modelBinderAttribute.BinderType,
						typeof(ModelBinderProvider),
						typeof(IModelBinder)
					});
				}
				Type type = modelBinderAttribute.BinderType.IsGenericTypeDefinition ? modelBinderAttribute.BinderType.MakeGenericType(modelType.GetGenericArguments()) : modelBinderAttribute.BinderType;
				IModelBinder modelBinder = (IModelBinder)Activator.CreateInstance(type);
				provider = new SimpleModelBinderProvider(modelType, modelBinder)
				{
					SuppressPrefixCheck = modelBinderAttribute.SuppressPrefixCheck
				};
			}
			return true;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000D13C File Offset: 0x0000B33C
		internal static bool TryGetProviderFromAttributes(Type modelType, out ModelBinderProvider provider)
		{
			ModelBinderAttribute modelBinderAttribute = ModelBindingHelper.GetModelBinderAttribute(modelType);
			if (modelBinderAttribute == null)
			{
				provider = null;
				return false;
			}
			return ModelBindingHelper.TryGetProviderFromAttribute(modelType, modelBinderAttribute, out provider);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000D160 File Offset: 0x0000B360
		internal static bool TryGetProviderFromAttributes(HttpParameterDescriptor parameterDescriptor, out ModelBinderProvider provider)
		{
			Type parameterType = parameterDescriptor.ParameterType;
			ModelBinderAttribute modelBinderAttribute = parameterDescriptor.GetCustomAttributes<ModelBinderAttribute>().FirstOrDefault<ModelBinderAttribute>();
			if (modelBinderAttribute == null)
			{
				modelBinderAttribute = ModelBindingHelper.GetModelBinderAttribute(parameterType);
			}
			if (modelBinderAttribute == null)
			{
				provider = null;
				return false;
			}
			return ModelBindingHelper.TryGetProviderFromAttribute(parameterType, modelBinderAttribute, out provider);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000D19C File Offset: 0x0000B39C
		private static ModelBinderAttribute GetModelBinderAttribute(Type modelType)
		{
			ModelBinderAttribute modelBinderAttribute;
			if (!ModelBindingHelper._modelBinderAttributeCache.TryGetValue(modelType, out modelBinderAttribute))
			{
				modelBinderAttribute = TypeDescriptorHelper.Get(modelType).GetAttributes().OfType<ModelBinderAttribute>().FirstOrDefault<ModelBinderAttribute>();
				ModelBindingHelper._modelBinderAttributeCache.TryAdd(modelType, modelBinderAttribute);
			}
			return modelBinderAttribute;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		internal static void ValidateBindingContext(ModelBindingContext bindingContext)
		{
			if (bindingContext == null)
			{
				throw Error.ArgumentNull("bindingContext");
			}
			if (bindingContext.ModelMetadata == null)
			{
				throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelMetadataCannotBeNull, new object[0]);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000D20C File Offset: 0x0000B40C
		internal static void ValidateBindingContext(ModelBindingContext bindingContext, Type requiredType, bool allowNullModel)
		{
			ModelBindingHelper.ValidateBindingContext(bindingContext);
			if (bindingContext.ModelType != requiredType)
			{
				throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelTypeIsWrong, new object[]
				{
					bindingContext.ModelType,
					requiredType
				});
			}
			if (!allowNullModel && bindingContext.Model == null)
			{
				throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelCannotBeNull, new object[]
				{
					requiredType
				});
			}
			if (bindingContext.Model != null && !requiredType.IsInstanceOfType(bindingContext.Model))
			{
				throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelInstanceIsWrong, new object[]
				{
					bindingContext.Model.GetType(),
					requiredType
				});
			}
		}

		// Token: 0x040000EB RID: 235
		private static readonly ConcurrentDictionary<Type, ModelBinderAttribute> _modelBinderAttributeCache = new ConcurrentDictionary<Type, ModelBinderAttribute>();
	}
}
