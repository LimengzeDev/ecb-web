using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000632 RID: 1586
	internal static class CollectionModelBinderUtil
	{
		// Token: 0x06004EE8 RID: 20200 RVA: 0x0011255C File Offset: 0x0011075C
		public static void CreateOrReplaceCollection<TElement>(ModelBindingContext bindingContext, IEnumerable<TElement> incomingElements, Func<ICollection<TElement>> creator)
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

		// Token: 0x06004EE9 RID: 20201 RVA: 0x001125D0 File Offset: 0x001107D0
		public static void CreateOrReplaceDictionary<TKey, TValue>(ModelBindingContext bindingContext, IEnumerable<KeyValuePair<TKey, TValue>> incomingElements, Func<IDictionary<TKey, TValue>> creator)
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

		// Token: 0x06004EEA RID: 20202 RVA: 0x00112660 File Offset: 0x00110860
		public static IModelBinder GetGenericBinder(Type supportedInterfaceType, Type newInstanceType, Type openBinderType, ModelMetadata modelMetadata)
		{
			Type[] typeArgumentsForUpdatableGenericCollection = CollectionModelBinderUtil.GetTypeArgumentsForUpdatableGenericCollection(supportedInterfaceType, newInstanceType, modelMetadata);
			if (typeArgumentsForUpdatableGenericCollection == null)
			{
				return null;
			}
			return (IModelBinder)Activator.CreateInstance(openBinderType.MakeGenericType(typeArgumentsForUpdatableGenericCollection));
		}

		// Token: 0x06004EEB RID: 20203 RVA: 0x0011268C File Offset: 0x0011088C
		public static IEnumerable<string> GetIndexNamesFromValueProviderResult(ValueProviderResult vpResultIndex)
		{
			IEnumerable<string> result = null;
			if (vpResultIndex != null)
			{
				string[] array = (string[])vpResultIndex.ConvertTo(typeof(string[]));
				if (array != null && array.Length != 0)
				{
					result = array;
				}
			}
			return result;
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x001126BE File Offset: 0x001108BE
		public static IEnumerable<string> GetZeroBasedIndexes()
		{
			int i = 0;
			for (;;)
			{
				yield return i.ToString(CultureInfo.InvariantCulture);
				int num = i;
				i = num + 1;
			}
			yield break;
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x001126C8 File Offset: 0x001108C8
		public static Type[] GetTypeArgumentsForUpdatableGenericCollection(Type supportedInterfaceType, Type newInstanceType, ModelMetadata modelMetadata)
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
			Type type2 = TypeHelpers.ExtractGenericInterface(type, typeof(ICollection<>));
			bool flag = (bool)type2.GetProperty("IsReadOnly").GetValue(modelMetadata.Model, null);
			if (flag)
			{
				return null;
			}
			return genericArguments;
		}
	}
}
