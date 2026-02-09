using System;

namespace System.Web.Profile
{
	// Token: 0x02000159 RID: 345
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class CustomProviderDataAttribute : Attribute
	{
		// Token: 0x060013BC RID: 5052 RVA: 0x0003900D File Offset: 0x0003720D
		public CustomProviderDataAttribute(string customProviderData)
		{
			this._CustomProviderData = customProviderData;
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x0003901C File Offset: 0x0003721C
		public string CustomProviderData
		{
			get
			{
				return this._CustomProviderData;
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00039024 File Offset: 0x00037224
		public override bool IsDefaultAttribute()
		{
			return string.IsNullOrEmpty(this._CustomProviderData);
		}

		// Token: 0x040014ED RID: 5357
		private string _CustomProviderData;
	}
}
