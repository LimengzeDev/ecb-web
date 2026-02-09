using System;
using System.Data.Common;
using System.Threading.Tasks;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B9 RID: 697
	internal abstract class DbConnectionBusy : DbConnectionClosed
	{
		// Token: 0x06002A46 RID: 10822 RVA: 0x0011814C File Offset: 0x0011754C
		protected DbConnectionBusy(ConnectionState state) : base(state, true, false)
		{
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x00118164 File Offset: 0x00117564
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			throw ADP.ConnectionAlreadyOpen(base.State);
		}
	}
}
