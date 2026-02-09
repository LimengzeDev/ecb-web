using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BA RID: 698
	internal sealed class DbConnectionClosedBusy : DbConnectionBusy
	{
		// Token: 0x06002A48 RID: 10824 RVA: 0x0011817C File Offset: 0x0011757C
		private DbConnectionClosedBusy() : base(ConnectionState.Closed)
		{
		}

		// Token: 0x04001B0E RID: 6926
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedBusy();
	}
}
