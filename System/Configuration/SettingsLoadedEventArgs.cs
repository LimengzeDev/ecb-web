using System;

namespace System.Configuration
{
	// Token: 0x0200007E RID: 126
	public class SettingsLoadedEventArgs : EventArgs
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x00020CAF File Offset: 0x0001EEAF
		public SettingsLoadedEventArgs(SettingsProvider provider)
		{
			this._provider = provider;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00020CBE File Offset: 0x0001EEBE
		public SettingsProvider Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x04000C0D RID: 3085
		private SettingsProvider _provider;
	}
}
