using System;

namespace System.Web.Profile
{
	// Token: 0x02000157 RID: 343
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class ProfileProviderAttribute : Attribute
	{
		// Token: 0x060013B7 RID: 5047 RVA: 0x00038FD4 File Offset: 0x000371D4
		public ProfileProviderAttribute(string providerName)
		{
			this._ProviderName = providerName;
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00038FE3 File Offset: 0x000371E3
		public string ProviderName
		{
			get
			{
				return this._ProviderName;
			}
		}

		// Token: 0x040014EB RID: 5355
		private string _ProviderName;
	}
}
