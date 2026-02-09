using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Transactions;

namespace System.Data.Odbc
{
	// Token: 0x02000293 RID: 659
	internal sealed class OdbcConnectionOpen : DbConnectionInternal
	{
		// Token: 0x06002819 RID: 10265 RVA: 0x0010DE30 File Offset: 0x0010D230
		internal OdbcConnectionOpen(OdbcConnection outerConnection, OdbcConnectionString connectionOptions)
		{
			OdbcEnvironmentHandle globalEnvironmentHandle = OdbcEnvironment.GetGlobalEnvironmentHandle();
			outerConnection.ConnectionHandle = new OdbcConnectionHandle(outerConnection, connectionOptions, globalEnvironmentHandle);
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x0010DE58 File Offset: 0x0010D258
		internal OdbcConnection OuterConnection
		{
			get
			{
				OdbcConnection odbcConnection = (OdbcConnection)base.Owner;
				if (odbcConnection == null)
				{
					throw ODBC.OpenConnectionNoOwner();
				}
				return odbcConnection;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0010DE7C File Offset: 0x0010D27C
		public override string ServerVersion
		{
			get
			{
				return this.OuterConnection.Open_GetServerVersion();
			}
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x0010DE94 File Offset: 0x0010D294
		protected override void Activate(Transaction transaction)
		{
			OdbcConnection.ExecutePermission.Demand();
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x0010DEAC File Offset: 0x0010D2AC
		public override DbTransaction BeginTransaction(IsolationLevel isolevel)
		{
			return this.BeginOdbcTransaction(isolevel);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0010DEC0 File Offset: 0x0010D2C0
		internal OdbcTransaction BeginOdbcTransaction(IsolationLevel isolevel)
		{
			return this.OuterConnection.Open_BeginTransaction(isolevel);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0010DEDC File Offset: 0x0010D2DC
		public override void ChangeDatabase(string value)
		{
			this.OuterConnection.Open_ChangeDatabase(value);
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0010DEF8 File Offset: 0x0010D2F8
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new OdbcReferenceCollection();
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0010DF0C File Offset: 0x0010D30C
		protected override void Deactivate()
		{
			base.NotifyWeakReference(0);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x0010DF20 File Offset: 0x0010D320
		public override void EnlistTransaction(Transaction transaction)
		{
			this.OuterConnection.Open_EnlistTransaction(transaction);
		}
	}
}
