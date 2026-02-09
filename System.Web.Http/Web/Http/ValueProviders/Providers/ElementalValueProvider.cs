using System;
using System.Globalization;

namespace System.Web.Http.ValueProviders.Providers
{
	// Token: 0x02000114 RID: 276
	internal sealed class ElementalValueProvider : IValueProvider
	{
		// Token: 0x060006C5 RID: 1733 RVA: 0x00018E19 File Offset: 0x00017019
		public ElementalValueProvider(string name, object rawValue, CultureInfo culture)
		{
			this.Name = name;
			this.RawValue = rawValue;
			this.Culture = culture;
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00018E36 File Offset: 0x00017036
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00018E3E File Offset: 0x0001703E
		public CultureInfo Culture { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00018E47 File Offset: 0x00017047
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00018E4F File Offset: 0x0001704F
		public string Name { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00018E58 File Offset: 0x00017058
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x00018E60 File Offset: 0x00017060
		public object RawValue { get; private set; }

		// Token: 0x060006CC RID: 1740 RVA: 0x00018E69 File Offset: 0x00017069
		public bool ContainsPrefix(string prefix)
		{
			return PrefixContainer.IsPrefixMatch(this.Name, prefix);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00018E77 File Offset: 0x00017077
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
