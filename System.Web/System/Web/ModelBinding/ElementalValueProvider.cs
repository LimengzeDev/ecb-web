using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063D RID: 1597
	internal sealed class ElementalValueProvider : IValueProvider
	{
		// Token: 0x06004F1F RID: 20255 RVA: 0x00112E16 File Offset: 0x00111016
		public ElementalValueProvider(string name, object rawValue, CultureInfo culture)
		{
			this.Name = name;
			this.RawValue = rawValue;
			this.Culture = culture;
		}

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06004F20 RID: 20256 RVA: 0x00112E33 File Offset: 0x00111033
		// (set) Token: 0x06004F21 RID: 20257 RVA: 0x00112E3B File Offset: 0x0011103B
		public CultureInfo Culture { get; private set; }

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06004F22 RID: 20258 RVA: 0x00112E44 File Offset: 0x00111044
		// (set) Token: 0x06004F23 RID: 20259 RVA: 0x00112E4C File Offset: 0x0011104C
		public string Name { get; private set; }

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06004F24 RID: 20260 RVA: 0x00112E55 File Offset: 0x00111055
		// (set) Token: 0x06004F25 RID: 20261 RVA: 0x00112E5D File Offset: 0x0011105D
		public object RawValue { get; private set; }

		// Token: 0x06004F26 RID: 20262 RVA: 0x00112E66 File Offset: 0x00111066
		public bool ContainsPrefix(string prefix)
		{
			return PrefixContainer.IsPrefixMatch(this.Name, prefix);
		}

		// Token: 0x06004F27 RID: 20263 RVA: 0x00112E74 File Offset: 0x00111074
		public ValueProviderResult GetValue(string key)
		{
			if (!string.Equals(key, this.Name, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return new ValueProviderResult(this.RawValue, Convert.ToString(this.RawValue, this.Culture), this.Culture);
		}
	}
}
