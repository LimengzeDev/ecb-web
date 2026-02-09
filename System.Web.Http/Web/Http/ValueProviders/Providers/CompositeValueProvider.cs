using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000110 RID: 272
	public class CompositeValueProvider : Collection<IValueProvider>, IEnumerableValueProvider, IValueProvider
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x00018995 File Offset: 0x00016B95
		public CompositeValueProvider()
		{
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0001899D File Offset: 0x00016B9D
		public CompositeValueProvider(IList<IValueProvider> list) : base(list)
		{
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000189A8 File Offset: 0x00016BA8
		public virtual bool ContainsPrefix(string prefix)
		{
			foreach (IValueProvider valueProvider in this)
			{
				if (valueProvider.ContainsPrefix(prefix))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000189FC File Offset: 0x00016BFC
		public virtual ValueProviderResult GetValue(string key)
		{
			foreach (IValueProvider valueProvider in this)
			{
				ValueProviderResult value = valueProvider.GetValue(key);
				if (value != null)
				{
					return value;
				}
			}
			return null;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00018A50 File Offset: 0x00016C50
		public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			foreach (IValueProvider provider in this)
			{
				IDictionary<string, string> keysFromPrefixFromProvider = CompositeValueProvider.GetKeysFromPrefixFromProvider(provider, prefix);
				if (keysFromPrefixFromProvider != null && keysFromPrefixFromProvider.Count > 0)
				{
					return keysFromPrefixFromProvider;
				}
			}
			return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00018AB8 File Offset: 0x00016CB8
		internal static IDictionary<string, string> GetKeysFromPrefixFromProvider(IValueProvider provider, string prefix)
		{
			IEnumerableValueProvider enumerableValueProvider = provider as IEnumerableValueProvider;
			if (enumerableValueProvider == null)
			{
				return null;
			}
			return enumerableValueProvider.GetKeysFromPrefix(prefix);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00018AD8 File Offset: 0x00016CD8
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00018AF0 File Offset: 0x00016CF0
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.SetItem(index, item);
		}
	}
}
