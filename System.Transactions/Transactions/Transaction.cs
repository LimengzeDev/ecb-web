using System;
using System.EnterpriseServices;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class Transaction : IDisposable, ISerializable
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00005A68 File Offset: 0x00004E68
		internal static bool EnterpriseServicesOk
		{
			get
			{
				if (Transaction._enterpriseServicesOk == EnterpriseServicesState.Unknown)
				{
					if (null != Type.GetType("System.EnterpriseServices.ContextUtil, System.EnterpriseServices, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false))
					{
						Transaction._enterpriseServicesOk = EnterpriseServicesState.Available;
					}
					else
					{
						Transaction._enterpriseServicesOk = EnterpriseServicesState.Unavailable;
					}
				}
				return Transaction._enterpriseServicesOk == EnterpriseServicesState.Available;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00005AA8 File Offset: 0x00004EA8
		internal static void VerifyEnterpriseServicesOk()
		{
			if (!Transaction.EnterpriseServicesOk)
			{
				throw new NotSupportedException(SR.GetString("EsNotSupported"));
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00005ACC File Offset: 0x00004ECC
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static Transaction JitSafeGetContextTransaction(ContextData contextData)
		{
			SafeIUnknown safeIUnknown = null;
			if (contextData.WeakDefaultComContext != null)
			{
				safeIUnknown = (SafeIUnknown)contextData.WeakDefaultComContext.Target;
			}
			if (contextData.DefaultComContextState == DefaultComContextState.Unknown || (contextData.DefaultComContextState == DefaultComContextState.Available && safeIUnknown == null))
			{
				try
				{
					NativeMethods.CoGetDefaultContext(-1, ref Transaction.IID_IObjContext, out safeIUnknown);
					contextData.WeakDefaultComContext = new WeakReference(safeIUnknown);
					contextData.DefaultComContextState = DefaultComContextState.Available;
				}
				catch (EntryPointNotFoundException exception)
				{
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceBase"), exception);
					}
					contextData.DefaultComContextState = DefaultComContextState.Unavailable;
				}
			}
			if (contextData.DefaultComContextState == DefaultComContextState.Available)
			{
				IntPtr zero = IntPtr.Zero;
				NativeMethods.CoGetContextToken(out zero);
				if (safeIUnknown.DangerousGetHandle() == zero)
				{
					return null;
				}
			}
			if (!ContextUtil.IsInTransaction)
			{
				return null;
			}
			return ContextUtil.SystemTransaction;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00005B9C File Offset: 0x00004F9C
		internal static Transaction GetContextTransaction(ContextData contextData)
		{
			if (Transaction.EnterpriseServicesOk)
			{
				return Transaction.JitSafeGetContextTransaction(contextData);
			}
			return null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00005BB8 File Offset: 0x00004FB8
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool UseServiceDomainForCurrent()
		{
			return !ContextUtil.IsDefaultContext();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00005BD0 File Offset: 0x00004FD0
		internal static EnterpriseServicesInteropOption InteropMode(TransactionScope currentScope)
		{
			if (currentScope != null)
			{
				return currentScope.InteropMode;
			}
			return EnterpriseServicesInteropOption.None;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00005BE8 File Offset: 0x00004FE8
		internal static Transaction FastGetTransaction(TransactionScope currentScope, ContextData contextData, out Transaction contextTransaction)
		{
			Transaction transaction = null;
			contextTransaction = null;
			contextTransaction = contextData.CurrentTransaction;
			switch (Transaction.InteropMode(currentScope))
			{
			case EnterpriseServicesInteropOption.None:
				transaction = contextTransaction;
				if (transaction == null && currentScope == null)
				{
					if (TransactionManager.currentDelegateSet)
					{
						transaction = TransactionManager.currentDelegate();
					}
					else
					{
						transaction = Transaction.GetContextTransaction(contextData);
					}
				}
				break;
			case EnterpriseServicesInteropOption.Automatic:
				if (Transaction.UseServiceDomainForCurrent())
				{
					transaction = Transaction.GetContextTransaction(contextData);
				}
				else
				{
					transaction = contextData.CurrentTransaction;
				}
				break;
			case EnterpriseServicesInteropOption.Full:
				transaction = Transaction.GetContextTransaction(contextData);
				break;
			}
			return transaction;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00005C6C File Offset: 0x0000506C
		internal static void GetCurrentTransactionAndScope(TxLookup defaultLookup, out Transaction current, out TransactionScope currentScope, out Transaction contextTransaction)
		{
			current = null;
			currentScope = null;
			contextTransaction = null;
			ContextData contextData = ContextData.LookupContextData(defaultLookup);
			if (contextData != null)
			{
				currentScope = contextData.CurrentScope;
				current = Transaction.FastGetTransaction(currentScope, contextData, out contextTransaction);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00005CA0 File Offset: 0x000050A0
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00005D14 File Offset: 0x00005114
		public static Transaction Current
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "Transaction.get_Current");
				}
				Transaction result = null;
				TransactionScope transactionScope = null;
				Transaction transaction = null;
				Transaction.GetCurrentTransactionAndScope(TxLookup.Default, out result, out transactionScope, out transaction);
				if (transactionScope != null && transactionScope.ScopeComplete)
				{
					throw new InvalidOperationException(SR.GetString("TransactionScopeComplete"));
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "Transaction.get_Current");
				}
				return result;
			}
			set
			{
				if (!TransactionManager._platformValidated)
				{
					TransactionManager.ValidatePlatform();
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "Transaction.set_Current");
				}
				if (Transaction.InteropMode(ContextData.TLSCurrentData.CurrentScope) != EnterpriseServicesInteropOption.None)
				{
					if (DiagnosticTrace.Error)
					{
						InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("CannotSetCurrent"));
					}
					throw new InvalidOperationException(SR.GetString("CannotSetCurrent"));
				}
				ContextData.TLSCurrentData.CurrentTransaction = value;
				CallContextCurrentData.ClearCurrentData(null, false);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "Transaction.set_Current");
				}
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00005DB8 File Offset: 0x000051B8
		internal bool Disposed
		{
			get
			{
				return this.disposed == 1;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00005DD0 File Offset: 0x000051D0
		internal Guid DistributedTxId
		{
			get
			{
				Guid result = Guid.Empty;
				if (this.internalTransaction != null)
				{
					result = this.internalTransaction.DistributedTxId;
				}
				return result;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00005DF8 File Offset: 0x000051F8
		private Transaction()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00005E0C File Offset: 0x0000520C
		internal Transaction(IsolationLevel isoLevel, InternalTransaction internalTransaction)
		{
			TransactionManager.ValidateIsolationLevel(isoLevel);
			this.isoLevel = isoLevel;
			if (IsolationLevel.Unspecified == this.isoLevel)
			{
				this.isoLevel = TransactionManager.DefaultIsolationLevel;
			}
			if (internalTransaction != null)
			{
				this.internalTransaction = internalTransaction;
				this.cloneId = Interlocked.Increment(ref this.internalTransaction.cloneCount);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005E60 File Offset: 0x00005260
		internal Transaction(OletxTransaction oleTransaction)
		{
			this.isoLevel = oleTransaction.IsolationLevel;
			this.internalTransaction = new InternalTransaction(this, oleTransaction);
			this.cloneId = Interlocked.Increment(ref this.internalTransaction.cloneCount);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005EA4 File Offset: 0x000052A4
		internal Transaction(IsolationLevel isoLevel, ISimpleTransactionSuperior superior)
		{
			TransactionManager.ValidateIsolationLevel(isoLevel);
			if (superior == null)
			{
				throw new ArgumentNullException("superior");
			}
			this.isoLevel = isoLevel;
			if (IsolationLevel.Unspecified == this.isoLevel)
			{
				this.isoLevel = TransactionManager.DefaultIsolationLevel;
			}
			this.internalTransaction = new InternalTransaction(this, superior);
			this.internalTransaction.SetPromoterTypeToMSDTC();
			this.cloneId = 1;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005F08 File Offset: 0x00005308
		public override int GetHashCode()
		{
			return this.internalTransaction.TransactionHash;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005F20 File Offset: 0x00005320
		public override bool Equals(object obj)
		{
			Transaction transaction = obj as Transaction;
			return !(null == transaction) && this.internalTransaction.TransactionHash == transaction.internalTransaction.TransactionHash;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005F58 File Offset: 0x00005358
		public static bool operator ==(Transaction x, Transaction y)
		{
			if (x != null)
			{
				return x.Equals(y);
			}
			return y == null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00005F74 File Offset: 0x00005374
		public static bool operator !=(Transaction x, Transaction y)
		{
			if (x != null)
			{
				return !x.Equals(y);
			}
			return y != null;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00005F94 File Offset: 0x00005394
		public TransactionInformation TransactionInformation
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.get_TransactionInformation");
				}
				if (this.Disposed)
				{
					throw new ObjectDisposedException("Transaction");
				}
				TransactionInformation transactionInformation = this.internalTransaction.transactionInformation;
				if (transactionInformation == null)
				{
					transactionInformation = new TransactionInformation(this.internalTransaction);
					this.internalTransaction.transactionInformation = transactionInformation;
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.get_TransactionInformation");
				}
				return transactionInformation;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00006014 File Offset: 0x00005414
		public IsolationLevel IsolationLevel
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.get_IsolationLevel");
				}
				if (this.Disposed)
				{
					throw new ObjectDisposedException("Transaction");
				}
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.get_IsolationLevel");
				}
				return this.isoLevel;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00006070 File Offset: 0x00005470
		public Guid PromoterType
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.get_PromoterType");
				}
				if (this.Disposed)
				{
					throw new ObjectDisposedException("Transaction");
				}
				InternalTransaction obj = this.internalTransaction;
				Guid promoterType;
				lock (obj)
				{
					promoterType = this.internalTransaction.promoterType;
				}
				return promoterType;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000060F4 File Offset: 0x000054F4
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public byte[] GetPromotedToken()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.GetPromotedToken");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			InternalTransaction obj = this.internalTransaction;
			byte[] array;
			lock (obj)
			{
				array = this.internalTransaction.State.PromotedToken(this.internalTransaction);
			}
			byte[] array2 = new byte[array.Length];
			Array.Copy(array, array2, array2.Length);
			return array2;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00006194 File Offset: 0x00005594
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Enlistment EnlistDurable(Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistDurable( IEnlistmentNotification )");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			if (enlistmentNotification == null)
			{
				throw new ArgumentNullException("enlistmentNotification");
			}
			if (enlistmentOptions != EnlistmentOptions.None && enlistmentOptions != EnlistmentOptions.EnlistDuringPrepareRequired)
			{
				throw new ArgumentOutOfRangeException("enlistmentOptions");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			Enlistment result;
			lock (obj)
			{
				Enlistment enlistment = this.internalTransaction.State.EnlistDurable(this.internalTransaction, resourceManagerIdentifier, enlistmentNotification, enlistmentOptions, this);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistDurable( IEnlistmentNotification )");
				}
				result = enlistment;
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000062A4 File Offset: 0x000056A4
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Enlistment EnlistDurable(Guid resourceManagerIdentifier, ISinglePhaseNotification singlePhaseNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistDurable( ISinglePhaseNotification )");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			if (singlePhaseNotification == null)
			{
				throw new ArgumentNullException("singlePhaseNotification");
			}
			if (enlistmentOptions != EnlistmentOptions.None && enlistmentOptions != EnlistmentOptions.EnlistDuringPrepareRequired)
			{
				throw new ArgumentOutOfRangeException("enlistmentOptions");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			Enlistment result;
			lock (obj)
			{
				Enlistment enlistment = this.internalTransaction.State.EnlistDurable(this.internalTransaction, resourceManagerIdentifier, singlePhaseNotification, enlistmentOptions, this);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistDurable( ISinglePhaseNotification )");
				}
				result = enlistment;
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000063B4 File Offset: 0x000057B4
		public void Rollback()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Rollback");
			}
			if (DiagnosticTrace.Warning)
			{
				TransactionRollbackCalledTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.TransactionTraceId);
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			InternalTransaction obj = this.internalTransaction;
			lock (obj)
			{
				this.internalTransaction.State.Rollback(this.internalTransaction, null);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Rollback");
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00006478 File Offset: 0x00005878
		public void Rollback(Exception e)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Rollback");
			}
			if (DiagnosticTrace.Warning)
			{
				TransactionRollbackCalledTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.TransactionTraceId);
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			InternalTransaction obj = this.internalTransaction;
			lock (obj)
			{
				this.internalTransaction.State.Rollback(this.internalTransaction, e);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Rollback");
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000653C File Offset: 0x0000593C
		public Enlistment EnlistVolatile(IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistVolatile( IEnlistmentNotification )");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (enlistmentNotification == null)
			{
				throw new ArgumentNullException("enlistmentNotification");
			}
			if (enlistmentOptions != EnlistmentOptions.None && enlistmentOptions != EnlistmentOptions.EnlistDuringPrepareRequired)
			{
				throw new ArgumentOutOfRangeException("enlistmentOptions");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			Enlistment result;
			lock (obj)
			{
				Enlistment enlistment = this.internalTransaction.State.EnlistVolatile(this.internalTransaction, enlistmentNotification, enlistmentOptions, this);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistVolatile( IEnlistmentNotification )");
				}
				result = enlistment;
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00006628 File Offset: 0x00005A28
		public Enlistment EnlistVolatile(ISinglePhaseNotification singlePhaseNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistVolatile( ISinglePhaseNotification )");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (singlePhaseNotification == null)
			{
				throw new ArgumentNullException("singlePhaseNotification");
			}
			if (enlistmentOptions != EnlistmentOptions.None && enlistmentOptions != EnlistmentOptions.EnlistDuringPrepareRequired)
			{
				throw new ArgumentOutOfRangeException("enlistmentOptions");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			Enlistment result;
			lock (obj)
			{
				Enlistment enlistment = this.internalTransaction.State.EnlistVolatile(this.internalTransaction, singlePhaseNotification, enlistmentOptions, this);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistVolatile( ISinglePhaseNotification )");
				}
				result = enlistment;
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00006714 File Offset: 0x00005B14
		public Transaction Clone()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Clone");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			Transaction result = this.InternalClone();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.Clone");
			}
			return result;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00006790 File Offset: 0x00005B90
		internal Transaction InternalClone()
		{
			Transaction transaction = new Transaction(this.isoLevel, this.internalTransaction);
			if (DiagnosticTrace.Verbose)
			{
				CloneCreatedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), transaction.TransactionTraceId);
			}
			return transaction;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000067CC File Offset: 0x00005BCC
		public DependentTransaction DependentClone(DependentCloneOption cloneOption)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.DependentClone");
			}
			if (cloneOption != DependentCloneOption.BlockCommitUntilComplete && cloneOption != DependentCloneOption.RollbackIfNotComplete)
			{
				throw new ArgumentOutOfRangeException("cloneOption");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			DependentTransaction dependentTransaction = new DependentTransaction(this.isoLevel, this.internalTransaction, cloneOption == DependentCloneOption.BlockCommitUntilComplete);
			if (DiagnosticTrace.Information)
			{
				DependentCloneCreatedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), dependentTransaction.TransactionTraceId, cloneOption);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.DependentClone");
			}
			return dependentTransaction;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00006888 File Offset: 0x00005C88
		internal TransactionTraceIdentifier TransactionTraceId
		{
			get
			{
				if (this.traceIdentifier == TransactionTraceIdentifier.Empty)
				{
					InternalTransaction obj = this.internalTransaction;
					lock (obj)
					{
						if (this.traceIdentifier == TransactionTraceIdentifier.Empty)
						{
							TransactionTraceIdentifier transactionTraceIdentifier = new TransactionTraceIdentifier(this.internalTransaction.TransactionTraceId.TransactionIdentifier, this.cloneId);
							Thread.MemoryBarrier();
							this.traceIdentifier = transactionTraceIdentifier;
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000033 RID: 51 RVA: 0x00006924 File Offset: 0x00005D24
		// (remove) Token: 0x06000034 RID: 52 RVA: 0x00006994 File Offset: 0x00005D94
		public event TransactionCompletedEventHandler TransactionCompleted
		{
			add
			{
				if (this.Disposed)
				{
					throw new ObjectDisposedException("Transaction");
				}
				InternalTransaction obj = this.internalTransaction;
				lock (obj)
				{
					this.internalTransaction.State.AddOutcomeRegistrant(this.internalTransaction, value);
				}
			}
			remove
			{
				InternalTransaction obj = this.internalTransaction;
				lock (obj)
				{
					this.internalTransaction.transactionCompletedDelegate = (TransactionCompletedEventHandler)Delegate.Remove(this.internalTransaction.transactionCompletedDelegate, value);
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000069FC File Offset: 0x00005DFC
		public void Dispose()
		{
			this.InternalDispose();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00006A10 File Offset: 0x00005E10
		internal virtual void InternalDispose()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "IDisposable.Dispose");
			}
			if (Interlocked.Exchange(ref this.disposed, 1) == 1)
			{
				return;
			}
			if ((long)Interlocked.Decrement(ref this.internalTransaction.cloneCount) == 0L)
			{
				this.internalTransaction.Dispose();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "IDisposable.Dispose");
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00006A84 File Offset: 0x00005E84
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "ISerializable.GetObjectData");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			lock (obj)
			{
				this.internalTransaction.State.GetObjectData(this.internalTransaction, serializationInfo, context);
			}
			if (DiagnosticTrace.Information)
			{
				TransactionSerializedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.TransactionTraceId);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "ISerializable.GetObjectData");
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00006B74 File Offset: 0x00005F74
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public bool EnlistPromotableSinglePhase(IPromotableSinglePhaseNotification promotableSinglePhaseNotification)
		{
			return this.EnlistPromotableSinglePhase(promotableSinglePhaseNotification, TransactionInterop.PromoterTypeDtc);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00006B90 File Offset: 0x00005F90
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public bool EnlistPromotableSinglePhase(IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Guid promoterType)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistPromotableSinglePhase");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (promotableSinglePhaseNotification == null)
			{
				throw new ArgumentNullException("promotableSinglePhaseNotification");
			}
			if (promoterType == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("PromoterTypeInvalid"));
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			bool result = false;
			InternalTransaction obj = this.internalTransaction;
			lock (obj)
			{
				result = this.internalTransaction.State.EnlistPromotableSinglePhase(this.internalTransaction, promotableSinglePhaseNotification, this, promoterType);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.EnlistPromotableSinglePhase");
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00006C88 File Offset: 0x00006088
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Enlistment PromoteAndEnlistDurable(Guid resourceManagerIdentifier, IPromotableSinglePhaseNotification promotableNotification, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "Transaction.PromoteAndEnlistDurable");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (resourceManagerIdentifier == Guid.Empty)
			{
				throw new ArgumentException(SR.GetString("BadResourceManagerId"), "resourceManagerIdentifier");
			}
			if (promotableNotification == null)
			{
				throw new ArgumentNullException("promotableNotification");
			}
			if (enlistmentNotification == null)
			{
				throw new ArgumentNullException("enlistmentNotification");
			}
			if (enlistmentOptions != EnlistmentOptions.None && enlistmentOptions != EnlistmentOptions.EnlistDuringPrepareRequired)
			{
				throw new ArgumentOutOfRangeException("enlistmentOptions");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			Enlistment result;
			lock (obj)
			{
				Enlistment enlistment = this.internalTransaction.State.PromoteAndEnlistDurable(this.internalTransaction, resourceManagerIdentifier, promotableNotification, enlistmentNotification, enlistmentOptions, this);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "Transaction.PromoteAndEnlistDurable");
				}
				result = enlistment;
			}
			return result;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00006DA8 File Offset: 0x000061A8
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public void SetDistributedTransactionIdentifier(IPromotableSinglePhaseNotification promotableNotification, Guid distributedTransactionIdentifier)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.SetDistributedTransactionIdentifier");
			}
			if (this.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			if (promotableNotification == null)
			{
				throw new ArgumentNullException("promotableNotification");
			}
			if (distributedTransactionIdentifier == Guid.Empty)
			{
				throw new ArgumentException("distributedTransactionIdentifier");
			}
			if (this.complete)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), this.DistributedTxId);
			}
			InternalTransaction obj = this.internalTransaction;
			lock (obj)
			{
				this.internalTransaction.State.SetDistributedTransactionId(this.internalTransaction, promotableNotification, distributedTransactionIdentifier);
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Transaction.SetDistributedTransactionIdentifier");
				}
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00006E94 File Offset: 0x00006294
		internal OletxTransaction Promote()
		{
			InternalTransaction obj = this.internalTransaction;
			OletxTransaction promotedTransaction;
			lock (obj)
			{
				this.internalTransaction.ThrowIfPromoterTypeIsNotMSDTC();
				this.internalTransaction.State.Promote(this.internalTransaction);
				promotedTransaction = this.internalTransaction.PromotedTransaction;
			}
			return promotedTransaction;
		}

		// Token: 0x0400002A RID: 42
		private static EnterpriseServicesState _enterpriseServicesOk = EnterpriseServicesState.Unknown;

		// Token: 0x0400002B RID: 43
		private static Guid IID_IObjContext = new Guid("000001c6-0000-0000-C000-000000000046");

		// Token: 0x0400002C RID: 44
		internal IsolationLevel isoLevel;

		// Token: 0x0400002D RID: 45
		internal bool complete;

		// Token: 0x0400002E RID: 46
		internal int cloneId;

		// Token: 0x0400002F RID: 47
		internal const int disposedTrueValue = 1;

		// Token: 0x04000030 RID: 48
		internal int disposed;

		// Token: 0x04000031 RID: 49
		internal InternalTransaction internalTransaction;

		// Token: 0x04000032 RID: 50
		internal TransactionTraceIdentifier traceIdentifier;
	}
}
