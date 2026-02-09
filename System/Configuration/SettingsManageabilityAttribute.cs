using System;

namespace System.Configuration
{
	// Token: 0x020000A0 RID: 160
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class SettingsManageabilityAttribute : Attribute
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x00022A02 File Offset: 0x00020C02
		public SettingsManageabilityAttribute(SettingsManageability manageability)
		{
			this._manageability = manageability;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00022A11 File Offset: 0x00020C11
		public SettingsManageability Manageability
		{
			get
			{
				return this._manageability;
			}
		}

		// Token: 0x04000C35 RID: 3125
		private readonly SettingsManageability _manageability;
	}
}
