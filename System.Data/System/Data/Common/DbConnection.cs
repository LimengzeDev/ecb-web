using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.Common
{
	// Token: 0x020002E3 RID: 739
	public abstract class DbConnection : Component, IDbConnection, IDisposable
	{
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002E94 RID: 11924
		// (set) Token: 0x06002E95 RID: 11925
		[DefaultValue("")]
		[ResCategory("DataCategory_Data")]
		[RecommendedAsConfigurable(true)]
		[SettingsBindable(true)]
		[RefreshProperties(RefreshProperties.All)]
		public abstract string ConnectionString { get; set; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002E96 RID: 11926 RVA: 0x00128F38 File Offset: 0x00128338
		[ResCategory("DataCategory_Data")]
		public virtual int ConnectionTimeout
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002E97 RID: 11927
		[ResCategory("DataCategory_Data")]
		public abstract string Database { get; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002E98 RID: 11928
		[ResCategory("DataCategory_Data")]
		public abstract string DataSource { get; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002E99 RID: 11929 RVA: 0x00128F48 File Offset: 0x00128348
		protected virtual DbProviderFactory DbProviderFactory
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x00128F58 File Offset: 0x00128358
		internal DbProviderFactory ProviderFactory
		{
			get
			{
				return this.DbProviderFactory;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002E9B RID: 11931
		[Browsable(false)]
		public abstract string ServerVersion { get; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002E9C RID: 11932
		[ResDescription("DbConnection_State")]
		[Browsable(false)]
		public abstract ConnectionState State { get; }

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002E9D RID: 11933 RVA: 0x00128F6C File Offset: 0x0012836C
		// (remove) Token: 0x06002E9E RID: 11934 RVA: 0x00128F90 File Offset: 0x00128390
		[ResDescription("DbConnection_StateChange")]
		[ResCategory("DataCategory_StateChange")]
		public virtual event StateChangeEventHandler StateChange
		{
			add
			{
				this._stateChangeEventHandler = (StateChangeEventHandler)Delegate.Combine(this._stateChangeEventHandler, value);
			}
			remove
			{
				this._stateChangeEventHandler = (StateChangeEventHandler)Delegate.Remove(this._stateChangeEventHandler, value);
			}
		}

		// Token: 0x06002E9F RID: 11935
		protected abstract DbTransaction BeginDbTransaction(IsolationLevel isolationLevel);

		// Token: 0x06002EA0 RID: 11936 RVA: 0x00128FB4 File Offset: 0x001283B4
		public DbTransaction BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x00128FC8 File Offset: 0x001283C8
		public DbTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x00128FDC File Offset: 0x001283DC
		IDbTransaction IDbConnection.BeginTransaction()
		{
			return this.BeginDbTransaction(IsolationLevel.Unspecified);
		}

		// Token: 0x06002EA3 RID: 11939 RVA: 0x00128FF0 File Offset: 0x001283F0
		IDbTransaction IDbConnection.BeginTransaction(IsolationLevel isolationLevel)
		{
			return this.BeginDbTransaction(isolationLevel);
		}

		// Token: 0x06002EA4 RID: 11940
		public abstract void Close();

		// Token: 0x06002EA5 RID: 11941
		public abstract void ChangeDatabase(string databaseName);

		// Token: 0x06002EA6 RID: 11942 RVA: 0x00129004 File Offset: 0x00128404
		public DbCommand CreateCommand()
		{
			return this.CreateDbCommand();
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x00129018 File Offset: 0x00128418
		IDbCommand IDbConnection.CreateCommand()
		{
			return this.CreateDbCommand();
		}

		// Token: 0x06002EA8 RID: 11944
		protected abstract DbCommand CreateDbCommand();

		// Token: 0x06002EA9 RID: 11945 RVA: 0x0012902C File Offset: 0x0012842C
		public virtual void EnlistTransaction(Transaction transaction)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x00129040 File Offset: 0x00128440
		public virtual DataTable GetSchema()
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x00129054 File Offset: 0x00128454
		public virtual DataTable GetSchema(string collectionName)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x00129068 File Offset: 0x00128468
		public virtual DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x0012907C File Offset: 0x0012847C
		protected virtual void OnStateChange(StateChangeEventArgs stateChange)
		{
			if (this._supressStateChangeForReconnection)
			{
				return;
			}
			StateChangeEventHandler stateChangeEventHandler = this._stateChangeEventHandler;
			if (stateChangeEventHandler != null)
			{
				stateChangeEventHandler(this, stateChange);
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x001290A4 File Offset: 0x001284A4
		// (set) Token: 0x06002EAF RID: 11951 RVA: 0x001290B8 File Offset: 0x001284B8
		internal bool ForceNewConnection { get; set; }

		// Token: 0x06002EB0 RID: 11952
		public abstract void Open();

		// Token: 0x06002EB1 RID: 11953 RVA: 0x001290CC File Offset: 0x001284CC
		public Task OpenAsync()
		{
			return this.OpenAsync(CancellationToken.None);
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x001290E4 File Offset: 0x001284E4
		public virtual Task OpenAsync(CancellationToken cancellationToken)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			if (cancellationToken.IsCancellationRequested)
			{
				taskCompletionSource.SetCanceled();
			}
			else
			{
				try
				{
					this.Open();
					taskCompletionSource.SetResult(null);
				}
				catch (Exception exception)
				{
					taskCompletionSource.SetException(exception);
				}
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x04001CB4 RID: 7348
		private StateChangeEventHandler _stateChangeEventHandler;

		// Token: 0x04001CB5 RID: 7349
		internal bool _supressStateChangeForReconnection;
	}
}
