using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064C RID: 1612
	public class DictionaryValueProvider<TValue> : IValueProvider
	{
		// Token: 0x06004F92 RID: 20370 RVA: 0x001144CE File Offset: 0x001126CE
		public DictionaryValueProvider(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._prefixes = new PrefixContainer(dictionary.Keys);
			this.AddValues(dictionary, culture);
		}

		// Token: 0x06004F93 RID: 20371 RVA: 0x00114510 File Offset: 0x00112710
		private void AddValues(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			foreach (KeyValuePair<string, TValue> keyValuePair in dictionary)
			{
				object obj = keyValuePair.Value;
				string attemptedValue = Convert.ToString(obj, culture);
				this._values[keyValuePair.Key] = new ValueProviderResult(obj, attemptedValue, culture);
			}
		}

		// Token: 0x06004F94 RID: 20372 RVA: 0x00114580 File Offset: 0x00112780
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this._prefixes.ContainsPrefix(prefix);
		}

		// Token: 0x06004F95 RID: 20373 RVA: 0x0011459C File Offset: 0x0011279C
		public virtual ValueProviderResult GetValue(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ValueProviderResult result;
			this._values.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x04002A86 RID: 10886
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002A87 RID: 10887
		private readonly Dictionary<string, ValueProviderResult> _values = new Dictionary<string, ValueProviderResult>(StringComparer.OrdinalIgnoreCase);
	}
}
