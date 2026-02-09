using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D0 RID: 208
	internal class RealOletxTransaction
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001C9FC File Offset: 0x0001BDFC
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0001CA10 File Offset: 0x0001BE10
		internal InternalTransaction InternalTransaction
		{
			get
			{
				return this.internalTransaction;
			}
			set
			{
				this.internalTransaction = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001CA24 File Offset: 0x0001BE24
		internal OletxTransactionManager OletxTransactionManagerInstance
		{
			get
			{
				return this.oletxTransactionManager;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001CA38 File Offset: 0x0001BE38
		internal Guid Identifier
		{
			get
			{
				if (this.txGuid.Equals(Guid.Empty))
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("CannotGetTransactionIdentifier"), null);
				}
				return this.txGuid;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001CA78 File Offset: 0x0001BE78
		internal Guid DistributedTxId
		{
			get
			{
				Guid result = Guid.Empty;
				if (this.InternalTransaction != null)
				{
					result = this.InternalTransaction.DistributedTxId;
				}
				return result;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001CAA0 File Offset: 0x0001BEA0
		internal IsolationLevel TransactionIsolationLevel
		{
			get
			{
				return this.isolationLevel;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001CAB4 File Offset: 0x0001BEB4
		internal TransactionStatus Status
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001CAC8 File Offset: 0x0001BEC8
		internal Guid TxGuid
		{
			get
			{
				return this.txGuid;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001CADC File Offset: 0x0001BEDC
		internal void IncrementUndecidedEnlistments()
		{
			Interlocked.Increment(ref this.undecidedEnlistmentCount);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001CAF8 File Offset: 0x0001BEF8
		internal void DecrementUndecidedEnlistments()
		{
			Interlocked.Decrement(ref this.undecidedEnlistmentCount);
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001CB14 File Offset: 0x0001BF14
		internal int UndecidedEnlistments
		{
			get
			{
				return this.undecidedEnlistmentCount;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001CB28 File Offset: 0x0001BF28
		internal bool Doomed
		{
			get
			{
				return this.doomed;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001CB3C File Offset: 0x0001BF3C
		internal ITransactionShim TransactionShim
		{
			get
			{
				ITransactionShim transactionShim = this.transactionShim;
				if (transactionShim == null)
				{
					throw TransactionInDoubtException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionIndoubt"), null, this.DistributedTxId);
				}
				return transactionShim;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001CB78 File Offset: 0x0001BF78
		internal RealOletxTransaction(OletxTransactionManager transactionManager, ITransactionShim transactionShim, OutcomeEnlistment outcomeEnlistment, Guid identifier, OletxTransactionIsolationLevel oletxIsoLevel, bool isRoot)
		{
			bool flag = false;
			try
			{
				this.oletxTransactionManager = transactionManager;
				this.transactionShim = transactionShim;
				this.outcomeEnlistment = outcomeEnlistment;
				this.txGuid = identifier;
				this.isolationLevel = OletxTransactionManager.ConvertIsolationLevelFromProxyValue(oletxIsoLevel);
				this.status = TransactionStatus.Active;
				this.undisposedOletxTransactionCount = 0;
				this.phase0EnlistVolatilementContainerList = null;
				this.phase1EnlistVolatilementContainer = null;
				this.tooLateForEnlistments = false;
				this.internalTransaction = null;
				this.creationTime = DateTime.UtcNow;
				this.lastStateChangeTime = this.creationTime;
				this.internalClone = new OletxTransaction(this);
				if (this.outcomeEnlistment != null)
				{
					this.outcomeEnlistment.SetRealTransaction(this);
				}
				else
				{
					this.status = TransactionStatus.InDoubt;
				}
				if (DiagnosticTrace.HaveListeners)
				{
					DiagnosticTrace.TraceTransfer(this.txGuid);
				}
				flag = true;
			}
			finally
			{
				if (!flag && this.outcomeEnlistment != null)
				{
					this.outcomeEnlistment.UnregisterOutcomeCallback();
					this.outcomeEnlistment = null;
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001CC7C File Offset: 0x0001C07C
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x0001CC90 File Offset: 0x0001C090
		internal bool TooLateForEnlistments
		{
			get
			{
				return this.tooLateForEnlistments;
			}
			set
			{
				this.tooLateForEnlistments = value;
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001CCA4 File Offset: 0x0001C0A4
		internal OletxVolatileEnlistmentContainer AddDependentClone(bool delayCommit)
		{
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			IVoterBallotShim voterBallotShim = null;
			bool flag = false;
			bool flag2 = false;
			OletxVolatileEnlistmentContainer result = null;
			OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = null;
			OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer = null;
			bool flag3 = false;
			bool flag4 = false;
			IntPtr intPtr = IntPtr.Zero;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				lock (this)
				{
					if (delayCommit)
					{
						if (this.phase0EnlistVolatilementContainerList == null)
						{
							this.phase0EnlistVolatilementContainerList = new ArrayList(1);
						}
						if (this.phase0EnlistVolatilementContainerList.Count == 0)
						{
							oletxPhase0VolatileEnlistmentContainer = new OletxPhase0VolatileEnlistmentContainer(this);
							flag2 = true;
						}
						else
						{
							oletxPhase0VolatileEnlistmentContainer = (this.phase0EnlistVolatilementContainerList[this.phase0EnlistVolatilementContainerList.Count - 1] as OletxPhase0VolatileEnlistmentContainer);
							if (oletxPhase0VolatileEnlistmentContainer != null)
							{
								this.TakeContainerLock(oletxPhase0VolatileEnlistmentContainer, ref flag4);
							}
							if (!oletxPhase0VolatileEnlistmentContainer.NewEnlistmentsAllowed)
							{
								this.ReleaseContainerLock(oletxPhase0VolatileEnlistmentContainer, ref flag4);
								oletxPhase0VolatileEnlistmentContainer = new OletxPhase0VolatileEnlistmentContainer(this);
								flag2 = true;
							}
							else
							{
								flag2 = false;
							}
						}
						if (flag2)
						{
							intPtr = HandleTable.AllocHandle(oletxPhase0VolatileEnlistmentContainer);
						}
					}
					else if (this.phase1EnlistVolatilementContainer == null)
					{
						oletxPhase1VolatileEnlistmentContainer = new OletxPhase1VolatileEnlistmentContainer(this);
						flag = true;
						oletxPhase1VolatileEnlistmentContainer.voterHandle = HandleTable.AllocHandle(oletxPhase1VolatileEnlistmentContainer);
					}
					else
					{
						flag = false;
						oletxPhase1VolatileEnlistmentContainer = this.phase1EnlistVolatilementContainer;
					}
					try
					{
						if (oletxPhase0VolatileEnlistmentContainer != null)
						{
							this.TakeContainerLock(oletxPhase0VolatileEnlistmentContainer, ref flag4);
						}
						if (flag2)
						{
							this.transactionShim.Phase0Enlist(intPtr, out phase0EnlistmentShim);
							oletxPhase0VolatileEnlistmentContainer.Phase0EnlistmentShim = phase0EnlistmentShim;
						}
						if (flag)
						{
							this.OletxTransactionManagerInstance.dtcTransactionManagerLock.AcquireReaderLock(-1);
							try
							{
								this.transactionShim.CreateVoter(oletxPhase1VolatileEnlistmentContainer.voterHandle, out voterBallotShim);
								flag3 = true;
							}
							finally
							{
								this.OletxTransactionManagerInstance.dtcTransactionManagerLock.ReleaseReaderLock();
							}
							oletxPhase1VolatileEnlistmentContainer.VoterBallotShim = voterBallotShim;
						}
						if (delayCommit)
						{
							if (flag2)
							{
								this.phase0EnlistVolatilementContainerList.Add(oletxPhase0VolatileEnlistmentContainer);
							}
							oletxPhase0VolatileEnlistmentContainer.AddDependentClone();
							result = oletxPhase0VolatileEnlistmentContainer;
						}
						else
						{
							if (flag)
							{
								this.phase1EnlistVolatilementContainer = oletxPhase1VolatileEnlistmentContainer;
							}
							oletxPhase1VolatileEnlistmentContainer.AddDependentClone();
							result = oletxPhase1VolatileEnlistmentContainer;
						}
					}
					catch (COMException comException)
					{
						OletxTransactionManager.ProxyException(comException);
						throw;
					}
				}
			}
			finally
			{
				if (oletxPhase0VolatileEnlistmentContainer != null)
				{
					this.ReleaseContainerLock(oletxPhase0VolatileEnlistmentContainer, ref flag4);
				}
				if (intPtr != IntPtr.Zero && oletxPhase0VolatileEnlistmentContainer.Phase0EnlistmentShim == null)
				{
					HandleTable.FreeHandle(intPtr);
				}
				if (!flag3 && oletxPhase1VolatileEnlistmentContainer != null && oletxPhase1VolatileEnlistmentContainer.voterHandle != IntPtr.Zero && flag)
				{
					HandleTable.FreeHandle(oletxPhase1VolatileEnlistmentContainer.voterHandle);
				}
			}
			return result;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001CF0C File Offset: 0x0001C30C
		private void ReleaseContainerLock(OletxPhase0VolatileEnlistmentContainer localPhase0VolatileContainer, ref bool phase0ContainerLockAcquired)
		{
			if (phase0ContainerLockAcquired)
			{
				Monitor.Exit(localPhase0VolatileContainer);
				phase0ContainerLockAcquired = false;
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001CF28 File Offset: 0x0001C328
		private void TakeContainerLock(OletxPhase0VolatileEnlistmentContainer localPhase0VolatileContainer, ref bool phase0ContainerLockAcquired)
		{
			if (!phase0ContainerLockAcquired)
			{
				Monitor.Enter(localPhase0VolatileContainer);
				phase0ContainerLockAcquired = true;
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001CF44 File Offset: 0x0001C344
		internal IPromotedEnlistment CommonEnlistVolatile(IEnlistmentNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions, OletxTransaction oletxTransaction)
		{
			OletxVolatileEnlistment oletxVolatileEnlistment = null;
			bool flag = false;
			bool flag2 = false;
			OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = null;
			OletxPhase1VolatileEnlistmentContainer oletxPhase1VolatileEnlistmentContainer = null;
			IntPtr intPtr = IntPtr.Zero;
			IVoterBallotShim voterBallotShim = null;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			bool flag3 = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				lock (this)
				{
					oletxVolatileEnlistment = new OletxVolatileEnlistment(enlistmentNotification, enlistmentOptions, oletxTransaction);
					if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
					{
						if (this.phase0EnlistVolatilementContainerList == null)
						{
							this.phase0EnlistVolatilementContainerList = new ArrayList(1);
						}
						if (this.phase0EnlistVolatilementContainerList.Count == 0)
						{
							oletxPhase0VolatileEnlistmentContainer = new OletxPhase0VolatileEnlistmentContainer(this);
							flag2 = true;
						}
						else
						{
							oletxPhase0VolatileEnlistmentContainer = (this.phase0EnlistVolatilementContainerList[this.phase0EnlistVolatilementContainerList.Count - 1] as OletxPhase0VolatileEnlistmentContainer);
							if (!oletxPhase0VolatileEnlistmentContainer.NewEnlistmentsAllowed)
							{
								oletxPhase0VolatileEnlistmentContainer = new OletxPhase0VolatileEnlistmentContainer(this);
								flag2 = true;
							}
							else
							{
								flag2 = false;
							}
						}
						if (flag2)
						{
							intPtr = HandleTable.AllocHandle(oletxPhase0VolatileEnlistmentContainer);
						}
					}
					else if (this.phase1EnlistVolatilementContainer == null)
					{
						flag = true;
						oletxPhase1VolatileEnlistmentContainer = new OletxPhase1VolatileEnlistmentContainer(this);
						oletxPhase1VolatileEnlistmentContainer.voterHandle = HandleTable.AllocHandle(oletxPhase1VolatileEnlistmentContainer);
					}
					else
					{
						flag = false;
						oletxPhase1VolatileEnlistmentContainer = this.phase1EnlistVolatilementContainer;
					}
					try
					{
						if (flag2)
						{
							OletxPhase0VolatileEnlistmentContainer obj = oletxPhase0VolatileEnlistmentContainer;
							lock (obj)
							{
								this.transactionShim.Phase0Enlist(intPtr, out phase0EnlistmentShim);
								oletxPhase0VolatileEnlistmentContainer.Phase0EnlistmentShim = phase0EnlistmentShim;
							}
						}
						if (flag)
						{
							this.transactionShim.CreateVoter(oletxPhase1VolatileEnlistmentContainer.voterHandle, out voterBallotShim);
							flag3 = true;
							oletxPhase1VolatileEnlistmentContainer.VoterBallotShim = voterBallotShim;
						}
						if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
						{
							oletxPhase0VolatileEnlistmentContainer.AddEnlistment(oletxVolatileEnlistment);
							if (flag2)
							{
								this.phase0EnlistVolatilementContainerList.Add(oletxPhase0VolatileEnlistmentContainer);
							}
						}
						else
						{
							oletxPhase1VolatileEnlistmentContainer.AddEnlistment(oletxVolatileEnlistment);
							if (flag)
							{
								this.phase1EnlistVolatilementContainer = oletxPhase1VolatileEnlistmentContainer;
							}
						}
					}
					catch (COMException comException)
					{
						OletxTransactionManager.ProxyException(comException);
						throw;
					}
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero && oletxPhase0VolatileEnlistmentContainer.Phase0EnlistmentShim == null)
				{
					HandleTable.FreeHandle(intPtr);
				}
				if (!flag3 && oletxPhase1VolatileEnlistmentContainer != null && oletxPhase1VolatileEnlistmentContainer.voterHandle != IntPtr.Zero && flag)
				{
					HandleTable.FreeHandle(oletxPhase1VolatileEnlistmentContainer.voterHandle);
				}
			}
			return oletxVolatileEnlistment;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001D17C File Offset: 0x0001C57C
		internal IPromotedEnlistment EnlistVolatile(ISinglePhaseNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions, OletxTransaction oletxTransaction)
		{
			return this.CommonEnlistVolatile(enlistmentNotification, enlistmentOptions, oletxTransaction);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001D194 File Offset: 0x0001C594
		internal IPromotedEnlistment EnlistVolatile(IEnlistmentNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions, OletxTransaction oletxTransaction)
		{
			return this.CommonEnlistVolatile(enlistmentNotification, enlistmentOptions, oletxTransaction);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001D1AC File Offset: 0x0001C5AC
		internal void Commit()
		{
			try
			{
				this.transactionShim.Commit();
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_ABORTED == ex.ErrorCode || NativeMethods.XACT_E_INDOUBT == ex.ErrorCode)
				{
					Interlocked.CompareExchange<Exception>(ref this.innerException, ex, null);
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
				else
				{
					if (NativeMethods.XACT_E_ALREADYINPROGRESS == ex.ErrorCode)
					{
						throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), ex);
					}
					OletxTransactionManager.ProxyException(ex);
					throw;
				}
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001D25C File Offset: 0x0001C65C
		internal void Rollback()
		{
			Guid empty = Guid.Empty;
			lock (this)
			{
				if (TransactionStatus.Aborted != this.status && this.status != TransactionStatus.Active)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), null, this.DistributedTxId);
				}
				if (TransactionStatus.Aborted == this.status)
				{
					return;
				}
				if (0 < this.undecidedEnlistmentCount)
				{
					this.doomed = true;
				}
				else if (this.tooLateForEnlistments)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), null, this.DistributedTxId);
				}
				if (this.phase0EnlistVolatilementContainerList != null)
				{
					foreach (object obj in this.phase0EnlistVolatilementContainerList)
					{
						OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = (OletxPhase0VolatileEnlistmentContainer)obj;
						oletxPhase0VolatileEnlistmentContainer.RollbackFromTransaction();
					}
				}
				if (this.phase1EnlistVolatilementContainer != null)
				{
					this.phase1EnlistVolatilementContainer.RollbackFromTransaction();
				}
			}
			try
			{
				this.transactionShim.Abort();
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_ALREADYINPROGRESS != ex.ErrorCode)
				{
					OletxTransactionManager.ProxyException(ex);
					throw;
				}
				if (!this.doomed)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), ex, this.DistributedTxId);
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001D414 File Offset: 0x0001C814
		internal void OletxTransactionCreated()
		{
			Interlocked.Increment(ref this.undisposedOletxTransactionCount);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001D430 File Offset: 0x0001C830
		internal void OletxTransactionDisposed()
		{
			int num = Interlocked.Decrement(ref this.undisposedOletxTransactionCount);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001D44C File Offset: 0x0001C84C
		internal void FireOutcome(TransactionStatus statusArg)
		{
			lock (this)
			{
				if (statusArg == TransactionStatus.Committed)
				{
					if (DiagnosticTrace.Verbose)
					{
						TransactionCommittedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), this.TransactionTraceId);
					}
					this.status = TransactionStatus.Committed;
				}
				else if (statusArg == TransactionStatus.Aborted)
				{
					if (DiagnosticTrace.Warning)
					{
						TransactionAbortedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), this.TransactionTraceId);
					}
					this.status = TransactionStatus.Aborted;
				}
				else
				{
					if (DiagnosticTrace.Warning)
					{
						TransactionInDoubtTraceRecord.Trace(SR.GetString("TraceSourceOletx"), this.TransactionTraceId);
					}
					this.status = TransactionStatus.InDoubt;
				}
			}
			if (this.InternalTransaction != null)
			{
				InternalTransaction.DistributedTransactionOutcome(this.InternalTransaction, this.status);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001D51C File Offset: 0x0001C91C
		internal TransactionTraceIdentifier TransactionTraceId
		{
			get
			{
				if (TransactionTraceIdentifier.Empty == this.traceIdentifier)
				{
					lock (this)
					{
						if (TransactionTraceIdentifier.Empty == this.traceIdentifier && Guid.Empty != this.txGuid)
						{
							TransactionTraceIdentifier transactionTraceIdentifier = new TransactionTraceIdentifier(this.txGuid.ToString(), 0);
							Thread.MemoryBarrier();
							this.traceIdentifier = transactionTraceIdentifier;
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001D5C0 File Offset: 0x0001C9C0
		internal void TMDown()
		{
			lock (this)
			{
				if (this.phase0EnlistVolatilementContainerList != null)
				{
					foreach (object obj in this.phase0EnlistVolatilementContainerList)
					{
						OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = (OletxPhase0VolatileEnlistmentContainer)obj;
						oletxPhase0VolatileEnlistmentContainer.TMDown();
					}
				}
			}
			this.outcomeEnlistment.TMDown();
		}

		// Token: 0x040002E4 RID: 740
		private OletxTransactionManager oletxTransactionManager;

		// Token: 0x040002E5 RID: 741
		private ITransactionShim transactionShim;

		// Token: 0x040002E6 RID: 742
		private Guid txGuid;

		// Token: 0x040002E7 RID: 743
		private IsolationLevel isolationLevel;

		// Token: 0x040002E8 RID: 744
		internal Exception innerException;

		// Token: 0x040002E9 RID: 745
		private TransactionStatus status;

		// Token: 0x040002EA RID: 746
		private int undisposedOletxTransactionCount;

		// Token: 0x040002EB RID: 747
		internal ArrayList phase0EnlistVolatilementContainerList;

		// Token: 0x040002EC RID: 748
		internal OletxPhase1VolatileEnlistmentContainer phase1EnlistVolatilementContainer;

		// Token: 0x040002ED RID: 749
		private OutcomeEnlistment outcomeEnlistment;

		// Token: 0x040002EE RID: 750
		private int undecidedEnlistmentCount;

		// Token: 0x040002EF RID: 751
		private bool doomed;

		// Token: 0x040002F0 RID: 752
		internal int enlistmentCount;

		// Token: 0x040002F1 RID: 753
		private DateTime creationTime;

		// Token: 0x040002F2 RID: 754
		private DateTime lastStateChangeTime;

		// Token: 0x040002F3 RID: 755
		private TransactionTraceIdentifier traceIdentifier = TransactionTraceIdentifier.Empty;

		// Token: 0x040002F4 RID: 756
		internal OletxCommittableTransaction committableTransaction;

		// Token: 0x040002F5 RID: 757
		internal OletxTransaction internalClone;

		// Token: 0x040002F6 RID: 758
		private bool tooLateForEnlistments;

		// Token: 0x040002F7 RID: 759
		private InternalTransaction internalTransaction;
	}
}
