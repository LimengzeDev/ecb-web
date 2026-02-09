using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C7 RID: 711
	internal class DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x0011BF74 File Offset: 0x0011B374
		// (set) Token: 0x06002B0F RID: 11023 RVA: 0x0011BF88 File Offset: 0x0011B388
		internal DbConnectionPoolGroup PoolGroup
		{
			get
			{
				return this._poolGroup;
			}
			set
			{
				this._poolGroup = value;
			}
		}

		// Token: 0x04001B7A RID: 7034
		private DbConnectionPoolGroup _poolGroup;
	}
}
