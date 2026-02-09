using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C5 RID: 709
	internal sealed class DbConnectionPoolCountersNoCounters : DbConnectionPoolCounters
	{
		// Token: 0x06002AFE RID: 11006 RVA: 0x0011BA9C File Offset: 0x0011AE9C
		private DbConnectionPoolCountersNoCounters()
		{
		}

		// Token: 0x04001B6D RID: 7021
		public static readonly DbConnectionPoolCountersNoCounters SingletonInstance = new DbConnectionPoolCountersNoCounters();
	}
}
