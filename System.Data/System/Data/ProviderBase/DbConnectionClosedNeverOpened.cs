using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BD RID: 701
	internal sealed class DbConnectionClosedNeverOpened : DbConnectionClosed
	{
		// Token: 0x06002A51 RID: 10833 RVA: 0x00118284 File Offset: 0x00117684
		private DbConnectionClosedNeverOpened() : base(ConnectionState.Closed, false, true)
		{
		}

		// Token: 0x04001B11 RID: 6929
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedNeverOpened();
	}
}
