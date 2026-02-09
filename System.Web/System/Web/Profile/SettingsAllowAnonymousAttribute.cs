using System;

namespace System.Web.Profile
{
	// Token: 0x02000158 RID: 344
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsAllowAnonymousAttribute : Attribute
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x00038FEB File Offset: 0x000371EB
		public SettingsAllowAnonymousAttribute(bool allow)
		{
			this._Allow = allow;
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00038FFA File Offset: 0x000371FA
		public bool Allow
		{
			get
			{
				return this._Allow;
			}
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00039002 File Offset: 0x00037202
		public override bool IsDefaultAttribute()
		{
			return !this._Allow;
		}

		// Token: 0x040014EC RID: 5356
		private bool _Allow;
	}
}
