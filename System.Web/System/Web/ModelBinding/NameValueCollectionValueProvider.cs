using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace System.Web.ModelBinding
{
	// Token: 0x02000663 RID: 1635
	public class NameValueCollectionValueProvider : IValueProvider, IUnvalidatedValueProvider
	{
		// Token: 0x0600503A RID: 20538 RVA: 0x001150D1 File Offset: 0x001132D1
		public NameValueCollectionValueProvider(NameValueCollection collection, CultureInfo culture) : this(collection, null, culture)
		{
		}

		// Token: 0x0600503B RID: 20539 RVA: 0x001150DC File Offset: 0x001132DC
		public NameValueCollectionValueProvider(NameValueCollection collection, NameValueCollection unvalidatedCollection, CultureInfo culture)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this._culture = culture;
			this._prefixes = new PrefixContainer(collection.Keys.Cast<string>());
			this._validatedCollection = collection;
			this._unvalidatedCollection = (unvalidatedCollection ?? collection);
			foreach (object obj in collection)
			{
				string text = (string)obj;
				if (text != null)
				{
					this._values[text] = new NameValueCollectionValueProvider.ValueProviderResultPlaceholder(text, this);
				}
			}
		}

		// Token: 0x0600503C RID: 20540 RVA: 0x00115194 File Offset: 0x00113394
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this._prefixes.ContainsPrefix(prefix);
		}

		// Token: 0x0600503D RID: 20541 RVA: 0x001151B0 File Offset: 0x001133B0
		public virtual ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		// Token: 0x0600503E RID: 20542 RVA: 0x001151BC File Offset: 0x001133BC
		public virtual ValueProviderResult GetValue(string key, bool skipValidation)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			NameValueCollectionValueProvider.ValueProviderResultPlaceholder valueProviderResultPlaceholder;
			this._values.TryGetValue(key, out valueProviderResultPlaceholder);
			if (valueProviderResultPlaceholder == null)
			{
				return null;
			}
			if (!skipValidation)
			{
				return valueProviderResultPlaceholder.ValidatedResult;
			}
			return valueProviderResultPlaceholder.UnvalidatedResult;
		}

		// Token: 0x04002AB5 RID: 10933
		private readonly CultureInfo _culture;

		// Token: 0x04002AB6 RID: 10934
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002AB7 RID: 10935
		private readonly Dictionary<string, NameValueCollectionValueProvider.ValueProviderResultPlaceholder> _values = new Dictionary<string, NameValueCollectionValueProvider.ValueProviderResultPlaceholder>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04002AB8 RID: 10936
		private readonly NameValueCollection _validatedCollection;

		// Token: 0x04002AB9 RID: 10937
		private readonly NameValueCollection _unvalidatedCollection;

		// Token: 0x02000A2F RID: 2607
		private sealed class ValueProviderResultPlaceholder
		{
			// Token: 0x06006E4E RID: 28238 RVA: 0x0018951C File Offset: 0x0018771C
			public ValueProviderResultPlaceholder(string key, NameValueCollectionValueProvider valueProvider)
			{
				this._validatedResultAccessor = (() => NameValueCollectionValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, true));
				this._unvalidatedResultAccessor = (() => NameValueCollectionValueProvider.ValueProviderResultPlaceholder.GetResultFromCollection(key, valueProvider, false));
			}

			// Token: 0x06006E4F RID: 28239 RVA: 0x00189568 File Offset: 0x00187768
			private static ValueProviderResult GetResultFromCollection(string key, NameValueCollectionValueProvider valueProvider, bool useValidatedCollection)
			{
				NameValueCollection nameValueCollection = useValidatedCollection ? valueProvider._validatedCollection : valueProvider._unvalidatedCollection;
				string[] values = nameValueCollection.GetValues(key);
				string attemptedValue = nameValueCollection[key];
				return new ValueProviderResult(values, attemptedValue, valueProvider._culture);
			}

			// Token: 0x17001E33 RID: 7731
			// (get) Token: 0x06006E50 RID: 28240 RVA: 0x001895A4 File Offset: 0x001877A4
			public ValueProviderResult ValidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._validatedResult, this._validatedResultAccessor);
				}
			}

			// Token: 0x17001E34 RID: 7732
			// (get) Token: 0x06006E51 RID: 28241 RVA: 0x001895B7 File Offset: 0x001877B7
			public ValueProviderResult UnvalidatedResult
			{
				get
				{
					return LazyInitializer.EnsureInitialized<ValueProviderResult>(ref this._unvalidatedResult, this._unvalidatedResultAccessor);
				}
			}

			// Token: 0x04003AD6 RID: 15062
			private readonly Func<ValueProviderResult> _validatedResultAccessor;

			// Token: 0x04003AD7 RID: 15063
			private readonly Func<ValueProviderResult> _unvalidatedResultAccessor;

			// Token: 0x04003AD8 RID: 15064
			private ValueProviderResult _validatedResult;

			// Token: 0x04003AD9 RID: 15065
			private ValueProviderResult _unvalidatedResult;
		}
	}
}
