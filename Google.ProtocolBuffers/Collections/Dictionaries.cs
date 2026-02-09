using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000033 RID: 51
	public static class Dictionaries
	{
		// Token: 0x06000333 RID: 819 RVA: 0x00008B74 File Offset: 0x00006D74
		public static bool Equals<TKey, TValue>(IDictionary<TKey, TValue> left, IDictionary<TKey, TValue> right)
		{
			if (left.Count != right.Count)
			{
				return false;
			}
			foreach (KeyValuePair<TKey, TValue> keyValuePair in left)
			{
				TValue tvalue;
				if (!right.TryGetValue(keyValuePair.Key, out tvalue))
				{
					return false;
				}
				IEnumerable enumerable = keyValuePair.Value as IEnumerable;
				IEnumerable enumerable2 = tvalue as IEnumerable;
				if (enumerable == null || enumerable2 == null)
				{
					if (!object.Equals(keyValuePair.Value, tvalue))
					{
						return false;
					}
				}
				else if (!Enumerables.Equals(enumerable, enumerable2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00008C34 File Offset: 0x00006E34
		public static IDictionary<TKey, TValue> AsReadOnly<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
		{
			if (!dictionary.IsReadOnly)
			{
				return new ReadOnlyDictionary<TKey, TValue>(dictionary);
			}
			return dictionary;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00008C48 File Offset: 0x00006E48
		public static int GetHashCode<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
		{
			int num = 31;
			foreach (KeyValuePair<TKey, TValue> keyValuePair in dictionary)
			{
				TKey key = keyValuePair.Key;
				int num2 = key.GetHashCode() ^ Dictionaries.GetDeepHashCode(keyValuePair.Value);
				num ^= num2;
			}
			return num;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00008CBC File Offset: 0x00006EBC
		private static int GetDeepHashCode(object value)
		{
			IEnumerable enumerable = value as IEnumerable;
			if (enumerable == null)
			{
				return value.GetHashCode();
			}
			int num = 29;
			foreach (object obj in enumerable)
			{
				num = num * 37 + obj.GetHashCode();
			}
			return num;
		}
	}
}
