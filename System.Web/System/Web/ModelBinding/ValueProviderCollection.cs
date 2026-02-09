using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066D RID: 1645
	public class ValueProviderCollection : Collection<IValueProvider>, IValueProvider, IUnvalidatedValueProvider
	{
		// Token: 0x06005058 RID: 20568 RVA: 0x00115422 File Offset: 0x00113622
		public ValueProviderCollection()
		{
		}

		// Token: 0x06005059 RID: 20569 RVA: 0x0011542A File Offset: 0x0011362A
		public ValueProviderCollection(IList<IValueProvider> list) : base(list)
		{
		}

		// Token: 0x0600505A RID: 20570 RVA: 0x00115434 File Offset: 0x00113634
		public virtual bool ContainsPrefix(string prefix)
		{
			return this.Any((IValueProvider vp) => vp.ContainsPrefix(prefix));
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x00115460 File Offset: 0x00113660
		public virtual ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x0011546C File Offset: 0x0011366C
		public virtual ValueProviderResult GetValue(string key, bool skipValidation)
		{
			return (from provider in this
			let result = ValueProviderCollection.GetValueFromProvider(provider, key, skipValidation)
			where result != null
			select result).FirstOrDefault<ValueProviderResult>();
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x001154EC File Offset: 0x001136EC
		internal static ValueProviderResult GetValueFromProvider(IValueProvider provider, string key, bool skipValidation)
		{
			IUnvalidatedValueProvider unvalidatedValueProvider = provider as IUnvalidatedValueProvider;
			if (unvalidatedValueProvider == null)
			{
				return provider.GetValue(key);
			}
			return unvalidatedValueProvider.GetValue(key, skipValidation);
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x00115513 File Offset: 0x00113713
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x0011552B File Offset: 0x0011372B
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}
	}
}
