using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Common
{
	// Token: 0x020002DE RID: 734
	public abstract class DbCommand : Component, IDbCommand, IDisposable
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002DE8 RID: 11752
		// (set) Token: 0x06002DE9 RID: 11753
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue("")]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_CommandText")]
		public abstract string CommandText { get; set; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002DEA RID: 11754
		// (set) Token: 0x06002DEB RID: 11755
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_CommandTimeout")]
		public abstract int CommandTimeout { get; set; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002DEC RID: 11756
		// (set) Token: 0x06002DED RID: 11757
		[RefreshProperties(RefreshProperties.All)]
		[DefaultValue(CommandType.Text)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_CommandType")]
		public abstract CommandType CommandType { get; set; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x00126B68 File Offset: 0x00125F68
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x00126B7C File Offset: 0x00125F7C
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResCategory("DataCategory_Data")]
		[ResDescription("DbCommand_Connection")]
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x00126B90 File Offset: 0x00125F90
		// (set) Token: 0x06002DF1 RID: 11761 RVA: 0x00126BA4 File Offset: 0x00125FA4
		IDbConnection IDbCommand.Connection
		{
			get
			{
				return this.DbConnection;
			}
			set
			{
				this.DbConnection = (DbConnection)value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002DF2 RID: 11762
		// (set) Token: 0x06002DF3 RID: 11763
		protected abstract DbConnection DbConnection { get; set; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002DF4 RID: 11764
		protected abstract DbParameterCollection DbParameterCollection { get; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06002DF5 RID: 11765
		// (set) Token: 0x06002DF6 RID: 11766
		protected abstract DbTransaction DbTransaction { get; set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06002DF7 RID: 11767
		// (set) Token: 0x06002DF8 RID: 11768
		[DesignOnly(true)]
		[DefaultValue(true)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public abstract bool DesignTimeVisible { get; set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x00126BC0 File Offset: 0x00125FC0
		[ResCategory("DataCategory_Data")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[ResDescription("DbCommand_Parameters")]
		public DbParameterCollection Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x00126BD4 File Offset: 0x00125FD4
		IDataParameterCollection IDbCommand.Parameters
		{
			get
			{
				return this.DbParameterCollection;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x00126BE8 File Offset: 0x00125FE8
		// (set) Token: 0x06002DFC RID: 11772 RVA: 0x00126BFC File Offset: 0x00125FFC
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ResDescription("DbCommand_Transaction")]
		public DbTransaction Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = value;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x00126C10 File Offset: 0x00126010
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x00126C24 File Offset: 0x00126024
		IDbTransaction IDbCommand.Transaction
		{
			get
			{
				return this.DbTransaction;
			}
			set
			{
				this.DbTransaction = (DbTransaction)value;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002DFF RID: 11775
		// (set) Token: 0x06002E00 RID: 11776
		[ResCategory("DataCategory_Update")]
		[DefaultValue(UpdateRowSource.Both)]
		[ResDescription("DbCommand_UpdatedRowSource")]
		public abstract UpdateRowSource UpdatedRowSource { get; set; }

		// Token: 0x06002E01 RID: 11777 RVA: 0x00126C40 File Offset: 0x00126040
		internal void CancelIgnoreFailure()
		{
			try
			{
				this.Cancel();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002E02 RID: 11778
		public abstract void Cancel();

		// Token: 0x06002E03 RID: 11779 RVA: 0x00126C74 File Offset: 0x00126074
		public DbParameter CreateParameter()
		{
			return this.CreateDbParameter();
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x00126C88 File Offset: 0x00126088
		IDbDataParameter IDbCommand.CreateParameter()
		{
			return this.CreateDbParameter();
		}

		// Token: 0x06002E05 RID: 11781
		protected abstract DbParameter CreateDbParameter();

		// Token: 0x06002E06 RID: 11782
		protected abstract DbDataReader ExecuteDbDataReader(CommandBehavior behavior);

		// Token: 0x06002E07 RID: 11783
		public abstract int ExecuteNonQuery();

		// Token: 0x06002E08 RID: 11784 RVA: 0x00126C9C File Offset: 0x0012609C
		public DbDataReader ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x00126CB0 File Offset: 0x001260B0
		IDataReader IDbCommand.ExecuteReader()
		{
			return this.ExecuteDbDataReader(CommandBehavior.Default);
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x00126CC4 File Offset: 0x001260C4
		public DbDataReader ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x00126CD8 File Offset: 0x001260D8
		IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
		{
			return this.ExecuteDbDataReader(behavior);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x00126CEC File Offset: 0x001260EC
		public Task<int> ExecuteNonQueryAsync()
		{
			return this.ExecuteNonQueryAsync(CancellationToken.None);
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x00126D04 File Offset: 0x00126104
		public virtual Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<int>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<int> result;
			try
			{
				result = Task.FromResult<int>(this.ExecuteNonQuery());
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<int>(ex);
			}
			return result;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x00126D84 File Offset: 0x00126184
		public Task<DbDataReader> ExecuteReaderAsync()
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, CancellationToken.None);
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x00126DA0 File Offset: 0x001261A0
		public Task<DbDataReader> ExecuteReaderAsync(CancellationToken cancellationToken)
		{
			return this.ExecuteReaderAsync(CommandBehavior.Default, cancellationToken);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x00126DB8 File Offset: 0x001261B8
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior)
		{
			return this.ExecuteReaderAsync(behavior, CancellationToken.None);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x00126DD4 File Offset: 0x001261D4
		public Task<DbDataReader> ExecuteReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			return this.ExecuteDbDataReaderAsync(behavior, cancellationToken);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x00126DEC File Offset: 0x001261EC
		protected virtual Task<DbDataReader> ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<DbDataReader>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<DbDataReader> result;
			try
			{
				result = Task.FromResult<DbDataReader>(this.ExecuteReader(behavior));
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<DbDataReader>(ex);
			}
			return result;
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x00126E6C File Offset: 0x0012626C
		public Task<object> ExecuteScalarAsync()
		{
			return this.ExecuteScalarAsync(CancellationToken.None);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x00126E84 File Offset: 0x00126284
		public virtual Task<object> ExecuteScalarAsync(CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return ADP.CreatedTaskWithCancellation<object>();
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationTokenRegistration = cancellationToken.Register(new Action(this.CancelIgnoreFailure));
			}
			Task<object> result;
			try
			{
				result = Task.FromResult<object>(this.ExecuteScalar());
			}
			catch (Exception ex)
			{
				cancellationTokenRegistration.Dispose();
				result = ADP.CreatedTaskWithException<object>(ex);
			}
			return result;
		}

		// Token: 0x06002E15 RID: 11797
		public abstract object ExecuteScalar();

		// Token: 0x06002E16 RID: 11798
		public abstract void Prepare();
	}
}
