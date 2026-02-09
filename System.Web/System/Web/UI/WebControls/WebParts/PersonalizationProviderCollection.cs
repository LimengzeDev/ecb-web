using System;
using System.Configuration.Provider;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200055A RID: 1370
	public sealed class PersonalizationProviderCollection : ProviderCollection
	{
		// Token: 0x1700148A RID: 5258
		public PersonalizationProvider this[string name]
		{
			get
			{
				return (PersonalizationProvider)base[name];
			}
		}

		// Token: 0x060045BA RID: 17850 RVA: 0x000E5DF4 File Offset: 0x000E3FF4
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is PersonalizationProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_the_interface", new object[]
				{
					provider.GetType().FullName,
					"PersonalizationProvider"
				}));
			}
			base.Add(provider);
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x000E5E4A File Offset: 0x000E404A
		public void CopyTo(PersonalizationProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
