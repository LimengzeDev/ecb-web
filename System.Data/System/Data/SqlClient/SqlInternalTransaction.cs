using System;
using System.Data.Common;
using System.Threading;

namespace System.Data.SqlClient
{
	// Token: 0x020001E4 RID: 484
	internal sealed class SqlInternalTransaction
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x000D51C4 File Offset: 0x000D45C4
		// (set) Token: 0x06001E32 RID: 7730 RVA: 0x000D51D8 File Offset: 0x000D45D8
		internal bool RestoreBrokenConnection { get; set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x000D51EC File Offset: 0x000D45EC
		// (set) Token: 0x06001E34 RID: 7732 RVA: 0x000D5200 File Offset: 0x000D4600
		internal bool ConnectionHasBeenRestored { get; set; }

		// Token: 0x06001E35 RID: 7733 RVA: 0x000D5214 File Offset: 0x000D4614
		internal SqlInternalTransaction(SqlInternalConnection innerConnection, TransactionType type, SqlTransaction outerTransaction) : this(innerConnection, type, outerTransaction, 0L)
		{
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000D522C File Offset: 0x000D462C
		internal SqlInternalTransaction(SqlInternalConnection innerConnection, TransactionType type, SqlTransaction outerTransaction, long transactionId)
		{
			Bid.PoolerTrace("<sc.SqlInternalTransaction.ctor|RES|CPOOL> %d#, Created for connection %d#, outer transaction %d#, Type %d\n", this.ObjectID, innerConnection.ObjectID, (outerTransaction != null) ? outerTransaction.ObjectID : -1, (int)type);
			this._innerConnection = innerConnection;
			this._transactionType = type;
			if (outerTransaction != null)
			{
				this._parent = new WeakReference(outerTransaction);
			}
			this._transactionId = transactionId;
			this.RestoreBrokenConnection = false;
			this.ConnectionHasBeenRestored = false;
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x000D52A8 File Offset: 0x000D46A8
		internal bool HasParentTransaction
		{
			get
			{
				return TransactionType.LocalFromAPI == this._transactionType || (TransactionType.LocalFromTSQL == this._transactionType && this._parent != null);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000D52D8 File Offset: 0x000D46D8
		internal bool IsAborted
		{
			get
			{
				return TransactionState.Aborted == this._transactionState;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000D52F0 File Offset: 0x000D46F0
		internal bool IsActive
		{
			get
			{
				return TransactionState.Active == this._transactionState;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000D5308 File Offset: 0x000D4708
		internal bool IsCommitted
		{
			get
			{
				return TransactionState.Committed == this._transactionState;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000D5320 File Offset: 0x000D4720
		internal bool IsCompleted
		{
			get
			{
				return TransactionState.Aborted == this._transactionState || TransactionState.Committed == this._transactionState || TransactionState.Unknown == this._transactionState;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000D534C File Offset: 0x000D474C
		internal bool IsContext
		{
			get
			{
				return TransactionType.Context == this._transactionType;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000D5364 File Offset: 0x000D4764
		internal bool IsDelegated
		{
			get
			{
				return TransactionType.Delegated == this._transactionType;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x000D537C File Offset: 0x000D477C
		internal bool IsDistributed
		{
			get
			{
				return TransactionType.Distributed == this._transactionType;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x000D5394 File Offset: 0x000D4794
		internal bool IsLocal
		{
			get
			{
				return TransactionType.LocalFromTSQL == this._transactionType || TransactionType.LocalFromAPI == this._transactionType || TransactionType.Context == this._transactionType;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x000D53C4 File Offset: 0x000D47C4
		internal bool IsOrphaned
		{
			get
			{
				return this._parent != null && this._parent.Target == null;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x000D53F4 File Offset: 0x000D47F4
		internal bool IsZombied
		{
			get
			{
				return this._innerConnection == null;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x000D540C File Offset: 0x000D480C
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x000D5420 File Offset: 0x000D4820
		internal int OpenResultsCount
		{
			get
			{
				return this._openResultCount;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x000D5434 File Offset: 0x000D4834
		internal SqlTransaction Parent
		{
			get
			{
				SqlTransaction result = null;
				if (this._parent != null)
				{
					result = (SqlTransaction)this._parent.Target;
				}
				return result;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001E45 RID: 7749 RVA: 0x000D5460 File Offset: 0x000D4860
		// (set) Token: 0x06001E46 RID: 7750 RVA: 0x000D5474 File Offset: 0x000D4874
		internal long TransactionId
		{
			get
			{
				return this._transactionId;
			}
			set
			{
				this._transactionId = value;
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000D5488 File Offset: 0x000D4888
		internal void Activate()
		{
			this._transactionState = TransactionState.Active;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000D549C File Offset: 0x000D489C
		private void CheckTransactionLevelAndZombie()
		{
			try
			{
				if (!this.IsZombied && this.GetServerTransactionLevel() == 0)
				{
					this.Zombie();
				}
			}
			catch (Exception e)
			{
				if (!ADP.IsCatchableExceptionType(e))
				{
					throw;
				}
				ADP.TraceExceptionWithoutRethrow(e);
				this.Zombie();
			}
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000D54F8 File Offset: 0x000D48F8
		internal void CloseFromConnection()
		{
			SqlInternalConnection innerConnection = this._innerConnection;
			Bid.PoolerTrace("<sc.SqlInteralTransaction.CloseFromConnection|RES|CPOOL> %d#, Closing\n", this.ObjectID);
			bool flag = true;
			try
			{
				innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.IfRollback, null, IsolationLevel.Unspecified, null, false);
			}
			catch (Exception e)
			{
				flag = ADP.IsCatchableExceptionType(e);
				throw;
			}
			finally
			{
				if (flag)
				{
					this.Zombie();
				}
			}
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000D5578 File Offset: 0x000D4978
		internal void Commit()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Commit|API> %d#", this.ObjectID);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Commit, null, IsolationLevel.Unspecified, null, false);
				if (!this.IsZombied && !this._innerConnection.IsYukonOrNewer)
				{
					this.Zombie();
				}
				else
				{
					this.ZombieParent();
				}
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					this.CheckTransactionLevelAndZombie();
				}
				throw;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000D563C File Offset: 0x000D4A3C
		internal void Completed(TransactionState transactionState)
		{
			this._transactionState = transactionState;
			this.Zombie();
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000D5658 File Offset: 0x000D4A58
		internal int DecrementAndObtainOpenResultCount()
		{
			int num = Interlocked.Decrement(ref this._openResultCount);
			if (num < 0)
			{
				throw SQL.OpenResultCountExceeded();
			}
			return num;
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000D567C File Offset: 0x000D4A7C
		internal void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000D5698 File Offset: 0x000D4A98
		private void Dispose(bool disposing)
		{
			Bid.PoolerTrace("<sc.SqlInteralTransaction.Dispose|RES|CPOOL> %d#, Disposing\n", this.ObjectID);
			if (disposing && this._innerConnection != null)
			{
				this._disposing = true;
				this.Rollback();
			}
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000D56D0 File Offset: 0x000D4AD0
		private int GetServerTransactionLevel()
		{
			int result;
			using (SqlCommand sqlCommand = new SqlCommand("set @out = @@trancount", (SqlConnection)this._innerConnection.Owner))
			{
				sqlCommand.Transaction = this.Parent;
				SqlParameter sqlParameter = new SqlParameter("@out", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlCommand.RunExecuteReader(CommandBehavior.Default, RunBehavior.UntilDone, false, "GetServerTransactionLevel");
				result = (int)sqlParameter.Value;
			}
			return result;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x000D5768 File Offset: 0x000D4B68
		internal int IncrementAndObtainOpenResultCount()
		{
			int num = Interlocked.Increment(ref this._openResultCount);
			if (num < 0)
			{
				throw SQL.OpenResultCountExceeded();
			}
			return num;
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x000D578C File Offset: 0x000D4B8C
		internal void InitParent(SqlTransaction transaction)
		{
			this._parent = new WeakReference(transaction);
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x000D57A8 File Offset: 0x000D4BA8
		internal void Rollback()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Rollback|API> %d#", this.ObjectID);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.IfRollback, null, IsolationLevel.Unspecified, null, false);
				this.Zombie();
			}
			catch (Exception e)
			{
				if (!ADP.IsCatchableExceptionType(e))
				{
					throw;
				}
				this.CheckTransactionLevelAndZombie();
				if (!this._disposing)
				{
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x000D585C File Offset: 0x000D4C5C
		internal void Rollback(string transactionName)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Rollback|API> %d#, transactionName='%ls'", this.ObjectID, transactionName);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				if (ADP.IsEmpty(transactionName))
				{
					throw SQL.NullEmptyTransactionName();
				}
				try
				{
					this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Rollback, transactionName, IsolationLevel.Unspecified, null, false);
					if (!this.IsZombied && !this._innerConnection.IsYukonOrNewer)
					{
						this.CheckTransactionLevelAndZombie();
					}
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this.CheckTransactionLevelAndZombie();
					}
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x000D5928 File Offset: 0x000D4D28
		internal void Save(string savePointName)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Save|API> %d#, savePointName='%ls'", this.ObjectID, savePointName);
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				if (ADP.IsEmpty(savePointName))
				{
					throw SQL.NullEmptyTransactionName();
				}
				try
				{
					this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Save, savePointName, IsolationLevel.Unspecified, null, false);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this.CheckTransactionLevelAndZombie();
					}
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x000D59C8 File Offset: 0x000D4DC8
		internal void Zombie()
		{
			this.ZombieParent();
			SqlInternalConnection innerConnection = this._innerConnection;
			this._innerConnection = null;
			if (innerConnection != null)
			{
				innerConnection.DisconnectTransaction(this);
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000D59F4 File Offset: 0x000D4DF4
		private void ZombieParent()
		{
			if (this._parent != null)
			{
				SqlTransaction sqlTransaction = (SqlTransaction)this._parent.Target;
				if (sqlTransaction != null)
				{
					sqlTransaction.Zombie();
				}
				this._parent = null;
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000D5A2C File Offset: 0x000D4E2C
		internal string TraceString()
		{
			return string.Format(null, "(ObjId={0}, tranId={1}, state={2}, type={3}, open={4}, disp={5}", new object[]
			{
				this.ObjectID,
				this._transactionId,
				this._transactionState,
				this._transactionType,
				this._openResultCount,
				this._disposing
			});
		}

		// Token: 0x0400113B RID: 4411
		internal const long NullTransactionId = 0L;

		// Token: 0x0400113C RID: 4412
		private TransactionState _transactionState;

		// Token: 0x0400113D RID: 4413
		private TransactionType _transactionType;

		// Token: 0x0400113E RID: 4414
		private long _transactionId;

		// Token: 0x0400113F RID: 4415
		private int _openResultCount;

		// Token: 0x04001140 RID: 4416
		private SqlInternalConnection _innerConnection;

		// Token: 0x04001141 RID: 4417
		private bool _disposing;

		// Token: 0x04001142 RID: 4418
		private WeakReference _parent;

		// Token: 0x04001143 RID: 4419
		private static int _objectTypeCount;

		// Token: 0x04001144 RID: 4420
		internal readonly int _objectID = Interlocked.Increment(ref SqlInternalTransaction._objectTypeCount);
	}
}
