using System;
using System.Configuration.Provider;

namespace System.Web.Caching
{
	// Token: 0x0200088A RID: 2186
	public sealed class OutputCacheProviderCollection : ProviderCollection
	{
		// Token: 0x17001CC7 RID: 7367
		public OutputCacheProvider this[string name]
		{
			get
			{
				return (OutputCacheProvider)base[name];
			}
		}

		// Token: 0x060066E0 RID: 26336 RVA: 0x0016A5A0 File Offset: 0x001687A0
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is OutputCacheProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[]
				{
					typeof(OutputCacheProvider).Name
				}), "provider");
			}
			base.Add(provider);
		}

		// Token: 0x060066E1 RID: 26337 RVA: 0x000E5E4A File Offset: 0x000E404A
		public void CopyTo(OutputCacheProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
