using System;

namespace System.Data.Common
{
	// Token: 0x020002FE RID: 766
	public abstract class DbTransaction : MarshalByRefObject, IDbTransaction, IDisposable
	{
		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x00130B9C File Offset: 0x0012FF9C
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x00130BB0 File Offset: 0x0012FFB0
		IDbConnection IDbTransaction.Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060030C6 RID: 12486
		protected abstract DbConnection DbConnection { get; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060030C7 RID: 12487
		public abstract IsolationLevel IsolationLevel { get; }

		// Token: 0x060030C8 RID: 12488
		public abstract void Commit();

		// Token: 0x060030C9 RID: 12489 RVA: 0x00130BC4 File Offset: 0x0012FFC4
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x00130BD8 File Offset: 0x0012FFD8
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x060030CB RID: 12491
		public abstract void Rollback();
	}
}
