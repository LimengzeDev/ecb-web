using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Internal
{
	// Token: 0x020000A2 RID: 162
	internal static class CollectionModelBinderUtil
	{
		// Token: 0x0600039C RID: 924 RVA: 0x0000E9EC File Offset: 0x0000CBEC
		internal static void CreateOrReplaceCollection<TElement>(ModelBindingContext bindingContext, IEnumerable<TElement> incomingElements, Func<ICollection<TElement>> creator)
		{
			ICollection<TElement> collection = bindingContext.Model as ICollection<TElement>;
			if (collection == null || collection.IsReadOnly)
			{
				collection = creator();
				bindingContext.Model = collection;
			}
			collection.Clear();
			foreach (TElement item in incomingElements)
			{
				collection.Add(item);
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000EA60 File Offset: 0x0000CC60
		internal static void CreateOrReplaceDictionary<TKey, TValue>(ModelBindingContext bindingContext, IEnumerable<KeyValuePair<TKey, TValue>> incomingElements, Func<IDictionary<TKey, TValue>> creator)
		{
			IDictionary<TKey, TValue> dictionary = bindingContext.Model as IDictionary<TKey, TValue>;
			if (dictionary == null || dictionary.IsReadOnly)
			{
				dictionary = creator();
				bindingContext.Model = dictionary;
			}
			dictionary.Clear();
			foreach (KeyValuePair<TKey, TValue> keyValuePair in incomingElements)
			{
				if (keyValuePair.Key != null)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		internal static IModelBinder GetGenericBinder(Type supportedInterfaceType, Type newInstanceType, Type openBinderType, Type modelType)
		{
			Type[] genericBinderTypeArgs = CollectionModelBinderUtil.GetGenericBinderTypeArgs(supportedInterfaceType, modelType);
			if (genericBinderTypeArgs == null)
			{
				return null;
			}
			Type c = newInstanceType.MakeGenericType(genericBinderTypeArgs);
			if (!modelType.IsAssignableFrom(c))
			{
				return null;
			}
			Type type = openBinderType.MakeGenericType(genericBinderTypeArgs);
			return (IModelBinder)Activator.CreateInstance(type);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000EB34 File Offset: 0x0000CD34
		internal static Type[] GetGenericBinderTypeArgs(Type supportedInterfaceType, Type modelType)
		{
			if (!modelType.IsGenericType || modelType.IsGenericTypeDefinition)
			{
				return null;
			}
			Type[] genericArguments = modelType.GetGenericArguments();
			if (genericArguments.Length != supportedInterfaceType.GetGenericArguments().Length)
			{
				return null;
			}
			return genericArguments;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000EB6C File Offset: 0x0000CD6C
		internal static IEnumerable<string> GetIndexNamesFromValueProviderResult(ValueProviderResult valueProviderResultIndex)
		{
			IEnumerable<string> result = null;
			if (valueProviderResultIndex != null)
			{
				string[] array = (string[])valueProviderResultIndex.ConvertTo(typeof(string[]));
				if (array != null && array.Length > 0)
				{
					result = array;
				}
			}
			return result;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000EC88 File Offset: 0x0000CE88
		internal static IEnumerable<string> GetZeroBasedIndexes()
		{
			int i = 0;
			for (;;)
			{
				yield return i.ToString(CultureInfo.InvariantCulture);
				i++;
			}
			yield break;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		internal static Type[] GetTypeArgumentsForUpdatableGenericCollection(Type supportedInterfaceType, Type newInstanceType, ModelMetadata modelMetadata)
		{
			if (!modelMetadata.ModelType.IsGenericType || modelMetadata.ModelType.IsGenericTypeDefinition)
			{
				return null;
			}
			Type[] genericArguments = modelMetadata.ModelType.GetGenericArguments();
			if (genericArguments.Length != supportedInterfaceType.GetGenericArguments().Length)
			{
				return null;
			}
			if (!modelMetadata.IsReadOnly)
			{
				Type c = newInstanceType.MakeGenericType(genericArguments);
				if (modelMetadata.ModelType.IsAssignableFrom(c))
				{
					return genericArguments;
				}
			}
			Type type = supportedInterfaceType.MakeGenericType(genericArguments);
			if (!type.IsInstanceOfType(modelMetadata.Model))
			{
				return null;
			}
			Type type2 = TypeHelper.ExtractGenericInterface(type, typeof(ICollection<>));
			bool flag = (bool)type2.GetProperty("IsReadOnly").GetValue(modelMetadata.Model, null);
			if (flag)
			{
				return null;
			}
			return genericArguments;
		}
	}
}
