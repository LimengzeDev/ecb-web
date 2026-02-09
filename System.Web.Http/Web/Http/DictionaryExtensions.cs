using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Web.Http
{
	// Token: 0x02000002 RID: 2
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static class DictionaryExtensions
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public static bool TryGetValue<T>(this IDictionary<string, object> collection, string key, out T value)
		{
			if (collection == null)
			{
				throw Error.ArgumentNull("collection");
			}
			object obj;
			if (collection.TryGetValue(key, out obj) && obj is T)
			{
				value = (T)((object)obj);
				return true;
			}
			value = default(T);
			return false;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000023D8 File Offset: 0x000005D8
		internal static IEnumerable<KeyValuePair<string, TValue>> FindKeysWithPrefix<TValue>(this IDictionary<string, TValue> dictionary, string prefix)
		{
			if (dictionary == null)
			{
				throw Error.ArgumentNull("dictionary");
			}
			if (prefix == null)
			{
				throw Error.ArgumentNull("prefix");
			}
			TValue exactMatchValue;
			if (dictionary.TryGetValue(prefix, out exactMatchValue))
			{
				yield return new KeyValuePair<string, TValue>(prefix, exactMatchValue);
			}
			foreach (KeyValuePair<string, TValue> entry in dictionary)
			{
				KeyValuePair<string, TValue> keyValuePair = entry;
				string key = keyValuePair.Key;
				if (key.Length > prefix.Length && key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
				{
					if (prefix.Length == 0)
					{
						yield return entry;
					}
					else
					{
						char charAfterPrefix = key[prefix.Length];
						char c = charAfterPrefix;
						if (c == '.' || c == '[')
						{
							yield return entry;
						}
					}
				}
			}
			yield break;
		}
	}
}
