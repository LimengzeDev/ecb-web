using System;
using System.EnterpriseServices;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x0200007F RID: 127
	public sealed class TransactionScope : IDisposable
	{
		// Token: 0x060003AD RID: 941 RVA: 0x00013550 File Offset: 0x00012950
		public TransactionScope() : this(TransactionScopeOption.Required)
		{
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00013564 File Offset: 0x00012964
		public TransactionScope(TransactionScopeOption scopeOption) : this(scopeOption, TransactionScopeAsyncFlowOption.Suppress)
		{
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001357C File Offset: 0x0001297C
		public TransactionScope(TransactionScopeAsyncFlowOption asyncFlowOption) : this(TransactionScopeOption.Required, asyncFlowOption)
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00013594 File Offset: 0x00012994
		public TransactionScope(TransactionScopeOption scopeOption, TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption )");
			}
			this.ValidateAndSetAsyncFlowOption(asyncFlowOption);
			if (this.NeedToCreateTransaction(scopeOption))
			{
				this.committableTransaction = new CommittableTransaction();
				this.expectedCurrent = this.committableTransaction.Clone();
			}
			if (DiagnosticTrace.Information)
			{
				if (null == this.expectedCurrent)
				{
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty, TransactionScopeResult.NoTransaction);
				}
				else
				{
					TransactionScopeResult txScopeResult;
					if (null == this.committableTransaction)
					{
						txScopeResult = TransactionScopeResult.UsingExistingCurrent;
					}
					else
					{
						txScopeResult = TransactionScopeResult.CreatedTransaction;
					}
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId, txScopeResult);
				}
			}
			this.PushScope();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption )");
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00013678 File Offset: 0x00012A78
		public TransactionScope(TransactionScopeOption scopeOption, TimeSpan scopeTimeout) : this(scopeOption, scopeTimeout, TransactionScopeAsyncFlowOption.Suppress)
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00013690 File Offset: 0x00012A90
		public TransactionScope(TransactionScopeOption scopeOption, TimeSpan scopeTimeout, TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TimeSpan )");
			}
			this.ValidateScopeTimeout("scopeTimeout", scopeTimeout);
			TimeSpan timeout = TransactionManager.ValidateTimeout(scopeTimeout);
			this.ValidateAndSetAsyncFlowOption(asyncFlowOption);
			if (this.NeedToCreateTransaction(scopeOption))
			{
				this.committableTransaction = new CommittableTransaction(timeout);
				this.expectedCurrent = this.committableTransaction.Clone();
			}
			if (null != this.expectedCurrent && null == this.committableTransaction && TimeSpan.Zero != scopeTimeout)
			{
				this.scopeTimer = new Timer(new TimerCallback(TransactionScope.TimerCallback), this, scopeTimeout, TimeSpan.Zero);
			}
			if (DiagnosticTrace.Information)
			{
				if (null == this.expectedCurrent)
				{
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty, TransactionScopeResult.NoTransaction);
				}
				else
				{
					TransactionScopeResult txScopeResult;
					if (null == this.committableTransaction)
					{
						txScopeResult = TransactionScopeResult.UsingExistingCurrent;
					}
					else
					{
						txScopeResult = TransactionScopeResult.CreatedTransaction;
					}
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId, txScopeResult);
				}
			}
			this.PushScope();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TimeSpan )");
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000137D0 File Offset: 0x00012BD0
		public TransactionScope(TransactionScopeOption scopeOption, TransactionOptions transactionOptions) : this(scopeOption, transactionOptions, TransactionScopeAsyncFlowOption.Suppress)
		{
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000137E8 File Offset: 0x00012BE8
		public TransactionScope(TransactionScopeOption scopeOption, TransactionOptions transactionOptions, TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TransactionOptions )");
			}
			this.ValidateScopeTimeout("transactionOptions.Timeout", transactionOptions.Timeout);
			TimeSpan timeout = transactionOptions.Timeout;
			transactionOptions.Timeout = TransactionManager.ValidateTimeout(transactionOptions.Timeout);
			TransactionManager.ValidateIsolationLevel(transactionOptions.IsolationLevel);
			this.ValidateAndSetAsyncFlowOption(asyncFlowOption);
			if (this.NeedToCreateTransaction(scopeOption))
			{
				this.committableTransaction = new CommittableTransaction(transactionOptions);
				this.expectedCurrent = this.committableTransaction.Clone();
			}
			else if (null != this.expectedCurrent && IsolationLevel.Unspecified != transactionOptions.IsolationLevel && this.expectedCurrent.IsolationLevel != transactionOptions.IsolationLevel)
			{
				throw new ArgumentException(SR.GetString("TransactionScopeIsolationLevelDifferentFromTransaction"), "transactionOptions.IsolationLevel");
			}
			if (null != this.expectedCurrent && null == this.committableTransaction && TimeSpan.Zero != timeout)
			{
				this.scopeTimer = new Timer(new TimerCallback(TransactionScope.TimerCallback), this, timeout, TimeSpan.Zero);
			}
			if (DiagnosticTrace.Information)
			{
				if (null == this.expectedCurrent)
				{
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty, TransactionScopeResult.NoTransaction);
				}
				else
				{
					TransactionScopeResult txScopeResult;
					if (null == this.committableTransaction)
					{
						txScopeResult = TransactionScopeResult.UsingExistingCurrent;
					}
					else
					{
						txScopeResult = TransactionScopeResult.CreatedTransaction;
					}
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId, txScopeResult);
				}
			}
			this.PushScope();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TransactionOptions )");
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00013990 File Offset: 0x00012D90
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public TransactionScope(TransactionScopeOption scopeOption, TransactionOptions transactionOptions, EnterpriseServicesInteropOption interopOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TransactionOptions, EnterpriseServicesInteropOption )");
			}
			this.ValidateScopeTimeout("transactionOptions.Timeout", transactionOptions.Timeout);
			TimeSpan timeout = transactionOptions.Timeout;
			transactionOptions.Timeout = TransactionManager.ValidateTimeout(transactionOptions.Timeout);
			TransactionManager.ValidateIsolationLevel(transactionOptions.IsolationLevel);
			this.ValidateInteropOption(interopOption);
			this.interopModeSpecified = true;
			this.interopOption = interopOption;
			if (this.NeedToCreateTransaction(scopeOption))
			{
				this.committableTransaction = new CommittableTransaction(transactionOptions);
				this.expectedCurrent = this.committableTransaction.Clone();
			}
			else if (null != this.expectedCurrent && IsolationLevel.Unspecified != transactionOptions.IsolationLevel && this.expectedCurrent.IsolationLevel != transactionOptions.IsolationLevel)
			{
				throw new ArgumentException(SR.GetString("TransactionScopeIsolationLevelDifferentFromTransaction"), "transactionOptions.IsolationLevel");
			}
			if (null != this.expectedCurrent && null == this.committableTransaction && TimeSpan.Zero != timeout)
			{
				this.scopeTimer = new Timer(new TimerCallback(TransactionScope.TimerCallback), this, timeout, TimeSpan.Zero);
			}
			if (DiagnosticTrace.Information)
			{
				if (null == this.expectedCurrent)
				{
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty, TransactionScopeResult.NoTransaction);
				}
				else
				{
					TransactionScopeResult txScopeResult;
					if (null == this.committableTransaction)
					{
						txScopeResult = TransactionScopeResult.UsingExistingCurrent;
					}
					else
					{
						txScopeResult = TransactionScopeResult.CreatedTransaction;
					}
					TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId, txScopeResult);
				}
			}
			this.PushScope();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( TransactionScopeOption, TransactionOptions, EnterpriseServicesInteropOption )");
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00013B44 File Offset: 0x00012F44
		public TransactionScope(Transaction transactionToUse) : this(transactionToUse, TransactionScopeAsyncFlowOption.Suppress)
		{
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00013B5C File Offset: 0x00012F5C
		public TransactionScope(Transaction transactionToUse, TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction )");
			}
			this.ValidateAndSetAsyncFlowOption(asyncFlowOption);
			this.Initialize(transactionToUse, TimeSpan.Zero, false);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction )");
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013BC8 File Offset: 0x00012FC8
		public TransactionScope(Transaction transactionToUse, TimeSpan scopeTimeout) : this(transactionToUse, scopeTimeout, TransactionScopeAsyncFlowOption.Suppress)
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00013BE0 File Offset: 0x00012FE0
		public TransactionScope(Transaction transactionToUse, TimeSpan scopeTimeout, TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction, TimeSpan )");
			}
			this.ValidateAndSetAsyncFlowOption(asyncFlowOption);
			this.Initialize(transactionToUse, scopeTimeout, false);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction, TimeSpan )");
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00013C48 File Offset: 0x00013048
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public TransactionScope(Transaction transactionToUse, TimeSpan scopeTimeout, EnterpriseServicesInteropOption interopOption)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction, TimeSpan, EnterpriseServicesInteropOption )");
			}
			this.ValidateInteropOption(interopOption);
			this.interopOption = interopOption;
			this.Initialize(transactionToUse, scopeTimeout, true);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.ctor( Transaction, TimeSpan, EnterpriseServicesInteropOption )");
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00013CB4 File Offset: 0x000130B4
		private bool NeedToCreateTransaction(TransactionScopeOption scopeOption)
		{
			bool result = false;
			this.CommonInitialize();
			switch (scopeOption)
			{
			case TransactionScopeOption.Required:
				this.expectedCurrent = this.savedCurrent;
				if (null == this.expectedCurrent)
				{
					result = true;
				}
				break;
			case TransactionScopeOption.RequiresNew:
				result = true;
				break;
			case TransactionScopeOption.Suppress:
				this.expectedCurrent = null;
				result = false;
				break;
			default:
				throw new ArgumentOutOfRangeException("scopeOption");
			}
			return result;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00013D18 File Offset: 0x00013118
		private void Initialize(Transaction transactionToUse, TimeSpan scopeTimeout, bool interopModeSpecified)
		{
			if (null == transactionToUse)
			{
				throw new ArgumentNullException("transactionToUse");
			}
			this.ValidateScopeTimeout("scopeTimeout", scopeTimeout);
			this.CommonInitialize();
			if (TimeSpan.Zero != scopeTimeout)
			{
				this.scopeTimer = new Timer(new TimerCallback(TransactionScope.TimerCallback), this, scopeTimeout, TimeSpan.Zero);
			}
			this.expectedCurrent = transactionToUse;
			this.interopModeSpecified = interopModeSpecified;
			if (DiagnosticTrace.Information)
			{
				TransactionScopeCreatedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId, TransactionScopeResult.TransactionPassed);
			}
			this.PushScope();
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00013DAC File Offset: 0x000131AC
		public void Dispose()
		{
			bool flag = false;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.Dispose");
			}
			if (this.disposed)
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.Dispose");
				}
				return;
			}
			if (this.scopeThread != Thread.CurrentThread && !this.AsyncFlowEnabled)
			{
				if (DiagnosticTrace.Error)
				{
					InvalidOperationExceptionTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("InvalidScopeThread"));
				}
				throw new InvalidOperationException(SR.GetString("InvalidScopeThread"));
			}
			Exception ex = null;
			try
			{
				this.disposed = true;
				TransactionScope currentScope = this.threadContextData.CurrentScope;
				Transaction transaction = null;
				Transaction transaction2 = Transaction.FastGetTransaction(currentScope, this.threadContextData, out transaction);
				if (!this.Equals(currentScope))
				{
					if (currentScope == null)
					{
						Transaction transaction3 = this.committableTransaction;
						if (transaction3 == null)
						{
							transaction3 = this.dependentTransaction;
						}
						transaction3.Rollback();
						flag = true;
						throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceBase"), SR.GetString("TransactionScopeInvalidNesting"), null, transaction3.DistributedTxId);
					}
					if (currentScope.interopOption != EnterpriseServicesInteropOption.None || ((!(null != currentScope.expectedCurrent) || currentScope.expectedCurrent.Equals(transaction2)) && (!(null != transaction2) || !(null == currentScope.expectedCurrent))))
					{
						goto IL_28C;
					}
					if (DiagnosticTrace.Warning)
					{
						TransactionTraceIdentifier currentTxTraceId;
						if (null == transaction2)
						{
							currentTxTraceId = TransactionTraceIdentifier.Empty;
						}
						else
						{
							currentTxTraceId = transaction2.TransactionTraceId;
						}
						TransactionTraceIdentifier scopeTxTraceId;
						if (null == this.expectedCurrent)
						{
							scopeTxTraceId = TransactionTraceIdentifier.Empty;
						}
						else
						{
							scopeTxTraceId = this.expectedCurrent.TransactionTraceId;
						}
						TransactionScopeCurrentChangedTraceRecord.Trace(SR.GetString("TraceSourceBase"), scopeTxTraceId, currentTxTraceId);
					}
					ex = TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceBase"), SR.GetString("TransactionScopeIncorrectCurrent"), null, (transaction2 == null) ? Guid.Empty : transaction2.DistributedTxId);
					if (!(null != transaction2))
					{
						goto IL_28C;
					}
					try
					{
						transaction2.Rollback();
						goto IL_28C;
					}
					catch (TransactionException)
					{
						goto IL_28C;
					}
					catch (ObjectDisposedException)
					{
						goto IL_28C;
					}
					IL_1EE:
					if (ex == null)
					{
						ex = TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceBase"), SR.GetString("TransactionScopeInvalidNesting"), null, (transaction2 == null) ? Guid.Empty : transaction2.DistributedTxId);
					}
					if (DiagnosticTrace.Warning)
					{
						if (null == currentScope.expectedCurrent)
						{
							TransactionScopeNestedIncorrectlyTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty);
						}
						else
						{
							TransactionScopeNestedIncorrectlyTraceRecord.Trace(SR.GetString("TraceSourceBase"), currentScope.expectedCurrent.TransactionTraceId);
						}
					}
					currentScope.complete = false;
					try
					{
						currentScope.InternalDispose();
					}
					catch (TransactionException)
					{
					}
					currentScope = this.threadContextData.CurrentScope;
					this.complete = false;
					IL_28C:
					if (!this.Equals(currentScope))
					{
						goto IL_1EE;
					}
				}
				else if (this.interopOption == EnterpriseServicesInteropOption.None && ((null != this.expectedCurrent && !this.expectedCurrent.Equals(transaction2)) || (null != transaction2 && null == this.expectedCurrent)))
				{
					if (DiagnosticTrace.Warning)
					{
						TransactionTraceIdentifier currentTxTraceId2;
						if (null == transaction2)
						{
							currentTxTraceId2 = TransactionTraceIdentifier.Empty;
						}
						else
						{
							currentTxTraceId2 = transaction2.TransactionTraceId;
						}
						TransactionTraceIdentifier scopeTxTraceId2;
						if (null == this.expectedCurrent)
						{
							scopeTxTraceId2 = TransactionTraceIdentifier.Empty;
						}
						else
						{
							scopeTxTraceId2 = this.expectedCurrent.TransactionTraceId;
						}
						TransactionScopeCurrentChangedTraceRecord.Trace(SR.GetString("TraceSourceBase"), scopeTxTraceId2, currentTxTraceId2);
					}
					if (ex == null)
					{
						ex = TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceBase"), SR.GetString("TransactionScopeIncorrectCurrent"), null, (transaction2 == null) ? Guid.Empty : transaction2.DistributedTxId);
					}
					if (null != transaction2)
					{
						try
						{
							transaction2.Rollback();
						}
						catch (TransactionException)
						{
						}
						catch (ObjectDisposedException)
						{
						}
					}
					this.complete = false;
				}
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					this.PopScope();
				}
			}
			this.InternalDispose();
			if (ex != null)
			{
				throw ex;
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.Dispose");
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00014210 File Offset: 0x00013610
		private void InternalDispose()
		{
			this.disposed = true;
			try
			{
				this.PopScope();
				if (DiagnosticTrace.Information)
				{
					if (null == this.expectedCurrent)
					{
						TransactionScopeDisposedTraceRecord.Trace(SR.GetString("TraceSourceBase"), TransactionTraceIdentifier.Empty);
					}
					else
					{
						TransactionScopeDisposedTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId);
					}
				}
				if (null != this.expectedCurrent)
				{
					if (!this.complete)
					{
						if (DiagnosticTrace.Warning)
						{
							TransactionScopeIncompleteTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId);
						}
						Transaction transaction = this.committableTransaction;
						if (transaction == null)
						{
							transaction = this.dependentTransaction;
						}
						transaction.Rollback();
					}
					else if (null != this.committableTransaction)
					{
						this.committableTransaction.Commit();
					}
					else
					{
						this.dependentTransaction.Complete();
					}
				}
			}
			finally
			{
				if (this.scopeTimer != null)
				{
					this.scopeTimer.Dispose();
				}
				if (null != this.committableTransaction)
				{
					this.committableTransaction.Dispose();
					this.expectedCurrent.Dispose();
				}
				if (null != this.dependentTransaction)
				{
					this.dependentTransaction.Dispose();
				}
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00014360 File Offset: 0x00013760
		public void Complete()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.Complete");
			}
			if (this.disposed)
			{
				throw new ObjectDisposedException("TransactionScope");
			}
			if (this.complete)
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceBase"), SR.GetString("DisposeScope"), null);
			}
			this.complete = true;
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceBase"), "TransactionScope.Complete");
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000143E0 File Offset: 0x000137E0
		private static void TimerCallback(object state)
		{
			TransactionScope transactionScope = state as TransactionScope;
			if (transactionScope == null)
			{
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceBase"), SR.GetString("TransactionScopeTimerObjectInvalid"));
				}
				throw TransactionException.Create(SR.GetString("TraceSourceBase"), SR.GetString("InternalError") + SR.GetString("TransactionScopeTimerObjectInvalid"), null);
			}
			transactionScope.Timeout();
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00014448 File Offset: 0x00013848
		private void Timeout()
		{
			if (!this.complete && null != this.expectedCurrent)
			{
				if (DiagnosticTrace.Warning)
				{
					TransactionScopeTimeoutTraceRecord.Trace(SR.GetString("TraceSourceBase"), this.expectedCurrent.TransactionTraceId);
				}
				try
				{
					this.expectedCurrent.Rollback();
				}
				catch (ObjectDisposedException exception)
				{
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceBase"), exception);
					}
				}
				catch (TransactionException exception2)
				{
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceBase"), exception2);
					}
				}
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00014504 File Offset: 0x00013904
		private void CommonInitialize()
		{
			this.ContextKey = new ContextKey();
			this.complete = false;
			this.dependentTransaction = null;
			this.disposed = false;
			this.committableTransaction = null;
			this.expectedCurrent = null;
			this.scopeTimer = null;
			this.scopeThread = Thread.CurrentThread;
			Transaction.GetCurrentTransactionAndScope(this.AsyncFlowEnabled ? TxLookup.DefaultCallContext : TxLookup.DefaultTLS, out this.savedCurrent, out this.savedCurrentScope, out this.contextTransaction);
			this.ValidateAsyncFlowOptionAndESInteropOption();
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001457C File Offset: 0x0001397C
		private void PushScope()
		{
			if (!this.interopModeSpecified)
			{
				this.interopOption = Transaction.InteropMode(this.savedCurrentScope);
			}
			this.SaveTLSContextData();
			if (this.AsyncFlowEnabled)
			{
				this.threadContextData = CallContextCurrentData.CreateOrGetCurrentData(this.ContextKey);
				if (this.savedCurrentScope == null && this.savedCurrent == null)
				{
					ContextData.TLSCurrentData = null;
				}
			}
			else
			{
				this.threadContextData = ContextData.TLSCurrentData;
				CallContextCurrentData.ClearCurrentData(this.ContextKey, false);
			}
			this.SetCurrent(this.expectedCurrent);
			this.threadContextData.CurrentScope = this;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00014610 File Offset: 0x00013A10
		private void PopScope()
		{
			bool flag = true;
			if (this.AsyncFlowEnabled)
			{
				CallContextCurrentData.ClearCurrentData(this.ContextKey, true);
			}
			if (this.scopeThread == Thread.CurrentThread)
			{
				this.RestoreSavedTLSContextData();
			}
			if (this.savedCurrentScope != null)
			{
				if (this.savedCurrentScope.AsyncFlowEnabled)
				{
					this.threadContextData = CallContextCurrentData.CreateOrGetCurrentData(this.savedCurrentScope.ContextKey);
				}
				else
				{
					if (this.savedCurrentScope.scopeThread != Thread.CurrentThread)
					{
						flag = false;
						ContextData.TLSCurrentData = null;
					}
					else
					{
						this.threadContextData = ContextData.TLSCurrentData;
					}
					CallContextCurrentData.ClearCurrentData(this.savedCurrentScope.ContextKey, false);
				}
			}
			else
			{
				CallContextCurrentData.ClearCurrentData(null, false);
				if (this.scopeThread != Thread.CurrentThread)
				{
					flag = false;
					ContextData.TLSCurrentData = null;
				}
				else
				{
					ContextData.TLSCurrentData = this.threadContextData;
				}
			}
			if (flag)
			{
				this.threadContextData.CurrentScope = this.savedCurrentScope;
				this.RestoreCurrent();
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000146F0 File Offset: 0x00013AF0
		private void SetCurrent(Transaction newCurrent)
		{
			if (this.dependentTransaction == null && this.committableTransaction == null && newCurrent != null)
			{
				this.dependentTransaction = newCurrent.DependentClone(DependentCloneOption.RollbackIfNotComplete);
			}
			switch (this.interopOption)
			{
			case EnterpriseServicesInteropOption.None:
				this.threadContextData.CurrentTransaction = newCurrent;
				return;
			case EnterpriseServicesInteropOption.Automatic:
				Transaction.VerifyEnterpriseServicesOk();
				if (Transaction.UseServiceDomainForCurrent())
				{
					this.PushServiceDomain(newCurrent);
					return;
				}
				this.threadContextData.CurrentTransaction = newCurrent;
				return;
			case EnterpriseServicesInteropOption.Full:
				Transaction.VerifyEnterpriseServicesOk();
				this.PushServiceDomain(newCurrent);
				return;
			default:
				return;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00014784 File Offset: 0x00013B84
		private void SaveTLSContextData()
		{
			if (this.savedTLSContextData == null)
			{
				this.savedTLSContextData = new ContextData(false);
			}
			this.savedTLSContextData.CurrentScope = ContextData.TLSCurrentData.CurrentScope;
			this.savedTLSContextData.CurrentTransaction = ContextData.TLSCurrentData.CurrentTransaction;
			this.savedTLSContextData.DefaultComContextState = ContextData.TLSCurrentData.DefaultComContextState;
			this.savedTLSContextData.WeakDefaultComContext = ContextData.TLSCurrentData.WeakDefaultComContext;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000147FC File Offset: 0x00013BFC
		private void RestoreSavedTLSContextData()
		{
			if (this.savedTLSContextData != null)
			{
				ContextData.TLSCurrentData.CurrentScope = this.savedTLSContextData.CurrentScope;
				ContextData.TLSCurrentData.CurrentTransaction = this.savedTLSContextData.CurrentTransaction;
				ContextData.TLSCurrentData.DefaultComContextState = this.savedTLSContextData.DefaultComContextState;
				ContextData.TLSCurrentData.WeakDefaultComContext = this.savedTLSContextData.WeakDefaultComContext;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00014868 File Offset: 0x00013C68
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void PushServiceDomain(Transaction newCurrent)
		{
			if ((newCurrent != null && newCurrent.Equals(ContextUtil.SystemTransaction)) || (newCurrent == null && ContextUtil.SystemTransaction == null))
			{
				return;
			}
			ServiceConfig serviceConfig = new ServiceConfig();
			try
			{
				if (newCurrent != null)
				{
					serviceConfig.Synchronization = SynchronizationOption.RequiresNew;
					ServiceDomain.Enter(serviceConfig);
					this.createdDoubleServiceDomain = true;
					serviceConfig.Synchronization = SynchronizationOption.Required;
					serviceConfig.BringYourOwnSystemTransaction = newCurrent;
				}
				ServiceDomain.Enter(serviceConfig);
				this.createdServiceDomain = true;
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_NOTRANSACTION == ex.ErrorCode)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionAlreadyOver"), ex, (newCurrent == null) ? Guid.Empty : newCurrent.DistributedTxId);
				}
				throw TransactionException.Create(SR.GetString("TraceSourceBase"), ex.Message, ex, (newCurrent == null) ? Guid.Empty : newCurrent.DistributedTxId);
			}
			finally
			{
				if (!this.createdServiceDomain && this.createdDoubleServiceDomain)
				{
					ServiceDomain.Leave();
				}
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000149A0 File Offset: 0x00013DA0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void JitSafeLeaveServiceDomain()
		{
			if (this.createdDoubleServiceDomain)
			{
				ServiceDomain.Leave();
			}
			ServiceDomain.Leave();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000149C4 File Offset: 0x00013DC4
		private void RestoreCurrent()
		{
			if (this.createdServiceDomain)
			{
				this.JitSafeLeaveServiceDomain();
			}
			this.threadContextData.CurrentTransaction = this.contextTransaction;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000149F0 File Offset: 0x00013DF0
		private void ValidateInteropOption(EnterpriseServicesInteropOption interopOption)
		{
			if (interopOption < EnterpriseServicesInteropOption.None || interopOption > EnterpriseServicesInteropOption.Full)
			{
				throw new ArgumentOutOfRangeException("interopOption");
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00014A10 File Offset: 0x00013E10
		private void ValidateScopeTimeout(string paramName, TimeSpan scopeTimeout)
		{
			if (scopeTimeout < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException(paramName);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00014A34 File Offset: 0x00013E34
		private void ValidateAndSetAsyncFlowOption(TransactionScopeAsyncFlowOption asyncFlowOption)
		{
			if (asyncFlowOption < TransactionScopeAsyncFlowOption.Suppress || asyncFlowOption > TransactionScopeAsyncFlowOption.Enabled)
			{
				throw new ArgumentOutOfRangeException("asyncFlowOption");
			}
			if (asyncFlowOption == TransactionScopeAsyncFlowOption.Enabled)
			{
				this.AsyncFlowEnabled = true;
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00014A60 File Offset: 0x00013E60
		private void ValidateAsyncFlowOptionAndESInteropOption()
		{
			if (this.AsyncFlowEnabled)
			{
				EnterpriseServicesInteropOption enterpriseServicesInteropOption = this.interopOption;
				if (!this.interopModeSpecified)
				{
					enterpriseServicesInteropOption = Transaction.InteropMode(this.savedCurrentScope);
				}
				if (enterpriseServicesInteropOption != EnterpriseServicesInteropOption.None)
				{
					throw new NotSupportedException(SR.GetString("AsyncFlowAndESInteropNotSupported"));
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00014AA4 File Offset: 0x00013EA4
		internal bool ScopeComplete
		{
			get
			{
				return this.complete;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00014AB8 File Offset: 0x00013EB8
		internal EnterpriseServicesInteropOption InteropMode
		{
			get
			{
				return this.interopOption;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00014ACC File Offset: 0x00013ECC
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00014AE0 File Offset: 0x00013EE0
		internal ContextKey ContextKey { get; private set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00014AF4 File Offset: 0x00013EF4
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00014B08 File Offset: 0x00013F08
		internal bool AsyncFlowEnabled { get; private set; }

		// Token: 0x04000104 RID: 260
		private bool complete;

		// Token: 0x04000105 RID: 261
		private Transaction savedCurrent;

		// Token: 0x04000106 RID: 262
		private Transaction contextTransaction;

		// Token: 0x04000107 RID: 263
		private TransactionScope savedCurrentScope;

		// Token: 0x04000108 RID: 264
		private ContextData threadContextData;

		// Token: 0x04000109 RID: 265
		private ContextData savedTLSContextData;

		// Token: 0x0400010A RID: 266
		private Transaction expectedCurrent;

		// Token: 0x0400010B RID: 267
		private CommittableTransaction committableTransaction;

		// Token: 0x0400010C RID: 268
		private DependentTransaction dependentTransaction;

		// Token: 0x0400010D RID: 269
		private bool disposed;

		// Token: 0x0400010E RID: 270
		private Timer scopeTimer;

		// Token: 0x0400010F RID: 271
		private Thread scopeThread;

		// Token: 0x04000110 RID: 272
		private bool createdServiceDomain;

		// Token: 0x04000111 RID: 273
		private bool createdDoubleServiceDomain;

		// Token: 0x04000112 RID: 274
		private bool interopModeSpecified;

		// Token: 0x04000113 RID: 275
		private EnterpriseServicesInteropOption interopOption;
	}
}
