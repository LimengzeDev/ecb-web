using System;
using System.Data.Common;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B8 RID: 696
	internal abstract class DbConnectionClosed : DbConnectionInternal
	{
		// Token: 0x06002A3B RID: 10811 RVA: 0x0011806C File Offset: 0x0011746C
		protected DbConnectionClosed(ConnectionState state, bool hidePassword, bool allowSetConnectionString) : base(state, hidePassword, allowSetConnectionString)
		{
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x00118084 File Offset: 0x00117484
		public override string ServerVersion
		{
			get
			{
				throw ADP.ClosedConnectionError();
			}
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x00118098 File Offset: 0x00117498
		protected override void Activate(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x001180AC File Offset: 0x001174AC
		public override DbTransaction BeginTransaction(IsolationLevel il)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x001180C0 File Offset: 0x001174C0
		public override void ChangeDatabase(string database)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x001180D4 File Offset: 0x001174D4
		internal override void CloseConnection(DbConnection owningObject, DbConnectionFactory connectionFactory)
		{
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x001180E4 File Offset: 0x001174E4
		protected override void Deactivate()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x001180F8 File Offset: 0x001174F8
		public override void EnlistTransaction(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x0011810C File Offset: 0x0011750C
		protected internal override DataTable GetSchema(DbConnectionFactory factory, DbConnectionPoolGroup poolGroup, DbConnection outerConnection, string collectionName, string[] restrictions)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x00118120 File Offset: 0x00117520
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x00118134 File Offset: 0x00117534
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			return base.TryOpenConnectionInternal(outerConnection, connectionFactory, retry, userOptions);
		}
	}
}
