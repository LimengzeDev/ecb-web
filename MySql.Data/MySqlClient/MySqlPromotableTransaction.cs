using System;
using System.Data;
using System.Transactions;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000019 RID: 25
	internal sealed class MySqlPromotableTransaction : IPromotableSinglePhaseNotification, ITransactionPromoter
	{
		// Token: 0x06000107 RID: 263 RVA: 0x000078F8 File Offset: 0x000068F8
		public MySqlPromotableTransaction(MySqlConnection connection, Transaction baseTransaction)
		{
			this.connection = connection;
			this.baseTransaction = baseTransaction;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000790E File Offset: 0x0000690E
		public Transaction BaseTransaction
		{
			get
			{
				return this.baseTransaction;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007916 File Offset: 0x00006916
		void IPromotableSinglePhaseNotification.Initialize()
		{
			this.simpleTransaction = this.connection.BeginTransaction();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000792C File Offset: 0x0000692C
		void IPromotableSinglePhaseNotification.Rollback(SinglePhaseEnlistment singlePhaseEnlistment)
		{
			this.simpleTransaction.Rollback();
			singlePhaseEnlistment.Aborted();
			DriverTransactionManager.RemoveDriverInTransaction(this.baseTransaction);
			this.connection.driver.CurrentTransaction = null;
			if (this.connection.State == ConnectionState.Closed)
			{
				this.connection.CloseFully();
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00007980 File Offset: 0x00006980
		void IPromotableSinglePhaseNotification.SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment)
		{
			this.simpleTransaction.Commit();
			singlePhaseEnlistment.Committed();
			DriverTransactionManager.RemoveDriverInTransaction(this.baseTransaction);
			this.connection.driver.CurrentTransaction = null;
			if (this.connection.State == ConnectionState.Closed)
			{
				this.connection.CloseFully();
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000079D2 File Offset: 0x000069D2
		byte[] ITransactionPromoter.Promote()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400013F RID: 319
		private MySqlConnection connection;

		// Token: 0x04000140 RID: 320
		private Transaction baseTransaction;

		// Token: 0x04000141 RID: 321
		private MySqlTransaction simpleTransaction;
	}
}
