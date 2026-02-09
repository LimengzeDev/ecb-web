using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	// Token: 0x020000B0 RID: 176
	public abstract class SettingsProvider : ProviderBase
	{
		// Token: 0x0600060A RID: 1546
		public abstract SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection);

		// Token: 0x0600060B RID: 1547
		public abstract void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection);

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600060C RID: 1548
		// (set) Token: 0x0600060D RID: 1549
		public abstract string ApplicationName { get; set; }
	}
}
