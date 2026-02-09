using System;
using System.Configuration.Provider;

namespace System.Web.Security
{
	// Token: 0x020005F5 RID: 1525
	public sealed class RoleProviderCollection : ProviderCollection
	{
		// Token: 0x06004D0F RID: 19727 RVA: 0x00108294 File Offset: 0x00106494
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is RoleProvider))
			{
				throw new ArgumentException(SR.GetString("Provider_must_implement_type", new object[]
				{
					typeof(RoleProvider).ToString()
				}), "provider");
			}
			base.Add(provider);
		}

		// Token: 0x170016AD RID: 5805
		public RoleProvider this[string name]
		{
			get
			{
				return (RoleProvider)base[name];
			}
		}

		// Token: 0x06004D11 RID: 19729 RVA: 0x000E5E4A File Offset: 0x000E404A
		public void CopyTo(RoleProvider[] array, int index)
		{
			base.CopyTo(array, index);
		}
	}
}
