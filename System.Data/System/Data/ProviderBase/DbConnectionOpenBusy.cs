using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BB RID: 699
	internal sealed class DbConnectionOpenBusy : DbConnectionBusy
	{
		// Token: 0x06002A4A RID: 10826 RVA: 0x001181A8 File Offset: 0x001175A8
		private DbConnectionOpenBusy() : base(ConnectionState.Open)
		{
		}

		// Token: 0x04001B0F RID: 6927
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionOpenBusy();
	}
}
