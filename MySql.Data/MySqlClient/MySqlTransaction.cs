using System;
using System.Data;
using System.Data.Common;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000062 RID: 98
	public sealed class MySqlTransaction : DbTransaction
	{
		// Token: 0x06000538 RID: 1336 RVA: 0x0001F75F File Offset: 0x0001E75F
		internal MySqlTransaction(MySqlConnection c, IsolationLevel il)
		{
			this.conn = c;
			this.level = il;
			this.open = true;
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001F77C File Offset: 0x0001E77C
		public new MySqlConnection Connection
		{
			get
			{
				return this.conn;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001F784 File Offset: 0x0001E784
		public override IsolationLevel IsolationLevel
		{
			get
			{
				return this.level;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001F78C File Offset: 0x0001E78C
		protected override DbConnection DbConnection
		{
			get
			{
				return this.conn;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001F794 File Offset: 0x0001E794
		public override void Commit()
		{
			if (this.conn == null || (this.conn.State != ConnectionState.Open && !this.conn.SoftClosed))
			{
				throw new InvalidOperationException("Connection must be valid and open to commit transaction");
			}
			if (!this.open)
			{
				throw new InvalidOperationException("Transaction has already been committed or is not pending");
			}
			MySqlCommand mySqlCommand = new MySqlCommand("COMMIT", this.conn);
			mySqlCommand.ExecuteNonQuery();
			this.open = false;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001F804 File Offset: 0x0001E804
		public override void Rollback()
		{
			if (this.conn == null || (this.conn.State != ConnectionState.Open && !this.conn.SoftClosed))
			{
				throw new InvalidOperationException("Connection must be valid and open to rollback transaction");
			}
			if (!this.open)
			{
				throw new InvalidOperationException("Transaction has already been rolled back or is not pending");
			}
			MySqlCommand mySqlCommand = new MySqlCommand("ROLLBACK", this.conn);
			mySqlCommand.ExecuteNonQuery();
			this.open = false;
		}

		// Token: 0x04000354 RID: 852
		private IsolationLevel level;

		// Token: 0x04000355 RID: 853
		private MySqlConnection conn;

		// Token: 0x04000356 RID: 854
		private bool open;
	}
}
