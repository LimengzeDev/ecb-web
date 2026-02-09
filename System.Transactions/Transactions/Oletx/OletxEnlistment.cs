using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CC RID: 204
	internal class OletxEnlistment : OletxBaseEnlistment, IPromotedEnlistment
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x000198E4 File Offset: 0x00018CE4
		internal Guid TransactionIdentifier
		{
			get
			{
				return this.transactionGuid;
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x000198F8 File Offset: 0x00018CF8
		internal OletxEnlistment(bool canDoSinglePhase, IEnlistmentNotificationInternal enlistmentNotification, Guid transactionGuid, EnlistmentOptions enlistmentOptions, OletxResourceManager oletxResourceManager, OletxTransaction oletxTransaction) : base(oletxResourceManager, oletxTransaction)
		{
			Guid empty = Guid.Empty;
			this.enlistmentShim = null;
			this.phase0Shim = null;
			this.canDoSinglePhase = canDoSinglePhase;
			this.iEnlistmentNotification = enlistmentNotification;
			this.state = OletxEnlistment.OletxEnlistmentState.Active;
			this.transactionGuid = transactionGuid;
			this.proxyPrepareInfoByteArray = null;
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentType.Durable, enlistmentOptions);
			}
			base.AddToEnlistmentTable();
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00019984 File Offset: 0x00018D84
		internal OletxEnlistment(IEnlistmentNotificationInternal enlistmentNotification, OletxTransactionStatus xactStatus, byte[] prepareInfoByteArray, OletxResourceManager oletxResourceManager) : base(oletxResourceManager, null)
		{
			Guid empty = Guid.Empty;
			this.enlistmentShim = null;
			this.phase0Shim = null;
			this.canDoSinglePhase = false;
			this.iEnlistmentNotification = enlistmentNotification;
			this.state = OletxEnlistment.OletxEnlistmentState.Active;
			int num = prepareInfoByteArray.Length;
			this.proxyPrepareInfoByteArray = new byte[num];
			Array.Copy(prepareInfoByteArray, this.proxyPrepareInfoByteArray, num);
			byte[] array = new byte[16];
			Array.Copy(this.proxyPrepareInfoByteArray, array, 16);
			this.transactionGuid = new Guid(array);
			this.transactionGuidString = this.transactionGuid.ToString();
			if (xactStatus != OletxTransactionStatus.OLETX_TRANSACTION_STATUS_PREPARED)
			{
				if (xactStatus == OletxTransactionStatus.OLETX_TRANSACTION_STATUS_ABORTED)
				{
					this.state = OletxEnlistment.OletxEnlistmentState.Aborting;
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Rollback);
					}
					this.iEnlistmentNotification.Rollback(this);
					goto IL_1D0;
				}
				if (xactStatus == OletxTransactionStatus.OLETX_TRANSACTION_STATUS_COMMITTED)
				{
					this.state = OletxEnlistment.OletxEnlistmentState.Committing;
					ArrayList reenlistList = oletxResourceManager.reenlistList;
					lock (reenlistList)
					{
						oletxResourceManager.reenlistPendingList.Add(this);
					}
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Commit);
					}
					this.iEnlistmentNotification.Commit(this);
					goto IL_1D0;
				}
			}
			else
			{
				this.state = OletxEnlistment.OletxEnlistmentState.Prepared;
				ArrayList reenlistList2 = oletxResourceManager.reenlistList;
				lock (reenlistList2)
				{
					oletxResourceManager.reenlistList.Add(this);
					oletxResourceManager.StartReenlistThread();
					goto IL_1D0;
				}
			}
			if (DiagnosticTrace.Critical)
			{
				InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), SR.GetString("OletxEnlistmentUnexpectedTransactionStatus"));
			}
			throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("OletxEnlistmentUnexpectedTransactionStatus"), null, base.DistributedTxId);
			IL_1D0:
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentType.Durable, EnlistmentOptions.None);
			}
			base.AddToEnlistmentTable();
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00019BBC File Offset: 0x00018FBC
		internal IEnlistmentNotificationInternal EnlistmentNotification
		{
			get
			{
				return this.iEnlistmentNotification;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00019BD0 File Offset: 0x00018FD0
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00019BE4 File Offset: 0x00018FE4
		internal IEnlistmentShim EnlistmentShim
		{
			get
			{
				return this.enlistmentShim;
			}
			set
			{
				this.enlistmentShim = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00019BF8 File Offset: 0x00018FF8
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00019C0C File Offset: 0x0001900C
		internal IPhase0EnlistmentShim Phase0EnlistmentShim
		{
			get
			{
				return this.phase0Shim;
			}
			set
			{
				lock (this)
				{
					if (value != null && (this.aborting || this.tmWentDown))
					{
						value.Phase0Done(false);
					}
					this.phase0Shim = value;
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x00019C70 File Offset: 0x00019070
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x00019C84 File Offset: 0x00019084
		internal OletxEnlistment.OletxEnlistmentState State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x00019C98 File Offset: 0x00019098
		internal byte[] ProxyPrepareInfoByteArray
		{
			get
			{
				return this.proxyPrepareInfoByteArray;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00019CAC File Offset: 0x000190AC
		internal void FinishEnlistment()
		{
			lock (this)
			{
				if (this.enlistmentShim == null)
				{
					this.oletxResourceManager.RemoveFromReenlistPending(this);
				}
				this.iEnlistmentNotification = null;
				base.RemoveFromEnlistmentTable();
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00019D10 File Offset: 0x00019110
		internal void TMDownFromInternalRM(OletxTransactionManager oletxTm)
		{
			lock (this)
			{
				if (this.oletxTransaction == null || oletxTm == this.oletxTransaction.realOletxTransaction.OletxTransactionManagerInstance)
				{
					this.tmWentDown = true;
				}
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00019D74 File Offset: 0x00019174
		public bool PrepareRequest(bool singlePhase, byte[] prepareInfo)
		{
			IEnlistmentShim enlistmentShim = null;
			OletxEnlistment.OletxEnlistmentState oletxEnlistmentState = OletxEnlistment.OletxEnlistmentState.Active;
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			lock (this)
			{
				if (this.state == OletxEnlistment.OletxEnlistmentState.Active)
				{
					oletxEnlistmentState = (this.state = OletxEnlistment.OletxEnlistmentState.Preparing);
				}
				else
				{
					oletxEnlistmentState = this.state;
				}
				enlistmentNotificationInternal = this.iEnlistmentNotification;
				enlistmentShim = this.EnlistmentShim;
				this.oletxTransaction.realOletxTransaction.TooLateForEnlistments = true;
			}
			bool result;
			if (OletxEnlistment.OletxEnlistmentState.Preparing == oletxEnlistmentState)
			{
				OletxRecoveryInformation thingToConvert = new OletxRecoveryInformation(prepareInfo);
				this.isSinglePhase = singlePhase;
				long num = (long)prepareInfo.Length;
				this.proxyPrepareInfoByteArray = new byte[num];
				Array.Copy(prepareInfo, this.proxyPrepareInfoByteArray, num);
				if (this.isSinglePhase && this.canDoSinglePhase)
				{
					ISinglePhaseNotificationInternal singlePhaseNotificationInternal = (ISinglePhaseNotificationInternal)enlistmentNotificationInternal;
					this.state = OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting;
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.SinglePhaseCommit);
					}
					singlePhaseNotificationInternal.SinglePhaseCommit(this);
					result = true;
				}
				else
				{
					byte[] resourceManagerRecoveryInformation = TransactionManager.ConvertToByteArray(thingToConvert);
					this.state = OletxEnlistment.OletxEnlistmentState.Preparing;
					this.prepareInfoByteArray = TransactionManager.GetRecoveryInformation(this.oletxResourceManager.oletxTransactionManager.CreationNodeName, resourceManagerRecoveryInformation);
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Prepare);
					}
					enlistmentNotificationInternal.Prepare(this);
					result = false;
				}
			}
			else
			{
				if (OletxEnlistment.OletxEnlistmentState.Prepared == oletxEnlistmentState)
				{
					try
					{
						enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.Prepared);
						return false;
					}
					catch (COMException comException)
					{
						OletxTransactionManager.ProxyException(comException);
						throw;
					}
				}
				if (OletxEnlistment.OletxEnlistmentState.Done == oletxEnlistmentState)
				{
					try
					{
						try
						{
							enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.ReadOnly);
							result = true;
						}
						finally
						{
							this.FinishEnlistment();
						}
						return result;
					}
					catch (COMException comException2)
					{
						OletxTransactionManager.ProxyException(comException2);
						throw;
					}
				}
				try
				{
					enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.Failed);
				}
				catch (COMException exception)
				{
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00019FA4 File Offset: 0x000193A4
		public void CommitRequest()
		{
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			IEnlistmentShim enlistmentShim = null;
			bool flag = false;
			lock (this)
			{
				if (OletxEnlistment.OletxEnlistmentState.Prepared == this.state)
				{
					OletxEnlistment.OletxEnlistmentState oletxEnlistmentState = this.state = OletxEnlistment.OletxEnlistmentState.Committing;
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				else
				{
					OletxEnlistment.OletxEnlistmentState oletxEnlistmentState2 = this.state;
					enlistmentShim = this.EnlistmentShim;
					flag = true;
				}
			}
			if (enlistmentNotificationInternal != null)
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Commit);
				}
				enlistmentNotificationInternal.Commit(this);
				return;
			}
			if (enlistmentShim != null)
			{
				try
				{
					enlistmentShim.CommitRequestDone();
				}
				catch (COMException ex)
				{
					if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
					{
						throw;
					}
					flag = true;
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
				finally
				{
					if (flag)
					{
						this.FinishEnlistment();
					}
				}
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001A0D0 File Offset: 0x000194D0
		public void AbortRequest()
		{
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			IEnlistmentShim enlistmentShim = null;
			bool flag = false;
			lock (this)
			{
				if (this.state == OletxEnlistment.OletxEnlistmentState.Active || OletxEnlistment.OletxEnlistmentState.Prepared == this.state)
				{
					OletxEnlistment.OletxEnlistmentState oletxEnlistmentState = this.state = OletxEnlistment.OletxEnlistmentState.Aborting;
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				else
				{
					OletxEnlistment.OletxEnlistmentState oletxEnlistmentState2 = this.state;
					if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing == this.state)
					{
						this.fabricateRollback = true;
					}
					else
					{
						flag = true;
					}
					enlistmentShim = this.EnlistmentShim;
				}
			}
			if (enlistmentNotificationInternal != null)
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Rollback);
				}
				enlistmentNotificationInternal.Rollback(this);
				return;
			}
			if (enlistmentShim != null)
			{
				try
				{
					enlistmentShim.AbortRequestDone();
				}
				catch (COMException ex)
				{
					if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
					{
						throw;
					}
					flag = true;
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
				finally
				{
					if (flag)
					{
						this.FinishEnlistment();
					}
				}
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001A214 File Offset: 0x00019614
		public void TMDown()
		{
			ArrayList reenlistList = this.oletxResourceManager.reenlistList;
			lock (reenlistList)
			{
				lock (this)
				{
					this.tmWentDown = true;
					if (OletxEnlistment.OletxEnlistmentState.Prepared == this.state || OletxEnlistment.OletxEnlistmentState.Committing == this.state)
					{
						this.oletxResourceManager.reenlistList.Add(this);
					}
				}
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001A2BC File Offset: 0x000196BC
		public void Phase0Request(bool abortingHint)
		{
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			OletxEnlistment.OletxEnlistmentState oletxEnlistmentState = OletxEnlistment.OletxEnlistmentState.Active;
			bool flag = false;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.Phase0Request");
			}
			OletxCommittableTransaction committableTransaction = this.oletxTransaction.realOletxTransaction.committableTransaction;
			if (committableTransaction != null && !committableTransaction.CommitCalled)
			{
				flag = true;
			}
			lock (this)
			{
				this.aborting = abortingHint;
				if (this.state == OletxEnlistment.OletxEnlistmentState.Active)
				{
					if (this.aborting || flag || this.tmWentDown)
					{
						if (this.phase0Shim == null)
						{
							goto IL_BE;
						}
						try
						{
							this.phase0Shim.Phase0Done(false);
							goto IL_CC;
						}
						catch (COMException exception)
						{
							if (DiagnosticTrace.Verbose)
							{
								ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
							}
							goto IL_CC;
						}
					}
					oletxEnlistmentState = (this.state = OletxEnlistment.OletxEnlistmentState.Phase0Preparing);
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				IL_BE:;
			}
			IL_CC:
			if (enlistmentNotificationInternal != null)
			{
				if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing != oletxEnlistmentState)
				{
					if (DiagnosticTrace.Verbose)
					{
						MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.Phase0Request");
					}
					return;
				}
				byte[] array = this.transactionGuid.ToByteArray();
				byte[] array2 = this.oletxResourceManager.resourceManagerIdentifier.ToByteArray();
				byte[] array3 = new byte[array.Length + array2.Length];
				Thread.MemoryBarrier();
				this.proxyPrepareInfoByteArray = array3;
				for (int i = 0; i < array.Length; i++)
				{
					this.proxyPrepareInfoByteArray[i] = array[i];
				}
				for (int i = 0; i < array2.Length; i++)
				{
					this.proxyPrepareInfoByteArray[array.Length + i] = array2[i];
				}
				OletxRecoveryInformation thingToConvert = new OletxRecoveryInformation(this.proxyPrepareInfoByteArray);
				byte[] resourceManagerRecoveryInformation = TransactionManager.ConvertToByteArray(thingToConvert);
				this.prepareInfoByteArray = TransactionManager.GetRecoveryInformation(this.oletxResourceManager.oletxTransactionManager.CreationNodeName, resourceManagerRecoveryInformation);
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Prepare);
				}
				enlistmentNotificationInternal.Prepare(this);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.Phase0Request");
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001A4DC File Offset: 0x000198DC
		public void EnlistmentDone()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.EnlistmentDone");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Done);
			}
			IEnlistmentShim enlistmentShim = null;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			OletxEnlistment.OletxEnlistmentState oletxEnlistmentState = OletxEnlistment.OletxEnlistmentState.Active;
			bool flag = false;
			bool flag3;
			lock (this)
			{
				oletxEnlistmentState = this.state;
				if (this.state == OletxEnlistment.OletxEnlistmentState.Active)
				{
					phase0EnlistmentShim = this.Phase0EnlistmentShim;
					if (phase0EnlistmentShim != null)
					{
						this.oletxTransaction.realOletxTransaction.DecrementUndecidedEnlistments();
					}
					flag3 = false;
				}
				else if (OletxEnlistment.OletxEnlistmentState.Preparing == this.state)
				{
					enlistmentShim = this.EnlistmentShim;
					flag3 = true;
				}
				else if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing == this.state)
				{
					phase0EnlistmentShim = this.Phase0EnlistmentShim;
					this.oletxTransaction.realOletxTransaction.DecrementUndecidedEnlistments();
					flag3 = this.fabricateRollback;
				}
				else
				{
					if (OletxEnlistment.OletxEnlistmentState.Committing != this.state && OletxEnlistment.OletxEnlistmentState.Aborting != this.state && OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting != this.state)
					{
						throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
					}
					enlistmentShim = this.EnlistmentShim;
					flag3 = true;
				}
				flag = this.fabricateRollback;
				this.state = OletxEnlistment.OletxEnlistmentState.Done;
			}
			try
			{
				if (enlistmentShim != null)
				{
					if (OletxEnlistment.OletxEnlistmentState.Preparing == oletxEnlistmentState)
					{
						try
						{
							enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.ReadOnly);
							goto IL_1AB;
						}
						finally
						{
							HandleTable.FreeHandle(this.phase1Handle);
						}
					}
					if (OletxEnlistment.OletxEnlistmentState.Committing == oletxEnlistmentState)
					{
						enlistmentShim.CommitRequestDone();
					}
					else if (OletxEnlistment.OletxEnlistmentState.Aborting == oletxEnlistmentState)
					{
						if (!flag)
						{
							enlistmentShim.AbortRequestDone();
						}
					}
					else
					{
						if (OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting != oletxEnlistmentState)
						{
							throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
						}
						enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.SinglePhase);
					}
				}
				else if (phase0EnlistmentShim != null)
				{
					if (oletxEnlistmentState == OletxEnlistment.OletxEnlistmentState.Active)
					{
						phase0EnlistmentShim.Unenlist();
					}
					else
					{
						if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing != oletxEnlistmentState)
						{
							throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
						}
						phase0EnlistmentShim.Phase0Done(true);
					}
				}
				IL_1AB:;
			}
			catch (COMException exception)
			{
				flag3 = true;
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
				}
			}
			finally
			{
				if (flag3)
				{
					this.FinishEnlistment();
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.EnlistmentDone");
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0001A740 File Offset: 0x00019B40
		public EnlistmentTraceIdentifier EnlistmentTraceId
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.get_TraceIdentifier");
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.get_TraceIdentifier");
				}
				return base.InternalTraceIdentifier;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001A784 File Offset: 0x00019B84
		public void Prepared()
		{
			int s_OK = NativeMethods.S_OK;
			IEnlistmentShim enlistmentShim = null;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			bool flag = false;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.Prepared");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Prepared);
			}
			lock (this)
			{
				if (OletxEnlistment.OletxEnlistmentState.Preparing == this.state)
				{
					enlistmentShim = this.EnlistmentShim;
				}
				else
				{
					if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing != this.state)
					{
						throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
					}
					phase0EnlistmentShim = this.Phase0EnlistmentShim;
					if (this.oletxTransaction.realOletxTransaction.Doomed || this.fabricateRollback)
					{
						this.fabricateRollback = true;
						flag = this.fabricateRollback;
					}
				}
				this.state = OletxEnlistment.OletxEnlistmentState.Prepared;
			}
			try
			{
				if (enlistmentShim != null)
				{
					enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.Prepared);
				}
				else if (phase0EnlistmentShim != null)
				{
					this.oletxTransaction.realOletxTransaction.DecrementUndecidedEnlistments();
					phase0EnlistmentShim.Phase0Done(!flag);
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					this.AbortRequest();
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN == ex.ErrorCode || NativeMethods.XACT_E_TMNOTAVAILABLE == ex.ErrorCode)
				{
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
				else
				{
					if (NativeMethods.XACT_E_PROTOCOL != ex.ErrorCode)
					{
						throw;
					}
					this.Phase0EnlistmentShim = null;
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.Prepared");
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001A944 File Offset: 0x00019D44
		public void ForceRollback()
		{
			this.ForceRollback(null);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001A958 File Offset: 0x00019D58
		public void ForceRollback(Exception e)
		{
			IEnlistmentShim enlistmentShim = null;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.ForceRollback");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.ForceRollback);
			}
			lock (this)
			{
				if (OletxEnlistment.OletxEnlistmentState.Preparing == this.state)
				{
					enlistmentShim = this.EnlistmentShim;
				}
				else
				{
					if (OletxEnlistment.OletxEnlistmentState.Phase0Preparing != this.state)
					{
						throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
					}
					phase0EnlistmentShim = this.Phase0EnlistmentShim;
					if (phase0EnlistmentShim != null)
					{
						this.oletxTransaction.realOletxTransaction.DecrementUndecidedEnlistments();
					}
				}
				this.state = OletxEnlistment.OletxEnlistmentState.Aborted;
			}
			Interlocked.CompareExchange<Exception>(ref this.oletxTransaction.realOletxTransaction.innerException, e, null);
			try
			{
				if (enlistmentShim != null)
				{
					try
					{
						enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.Failed);
					}
					finally
					{
						HandleTable.FreeHandle(this.phase1Handle);
					}
				}
				if (phase0EnlistmentShim != null)
				{
					phase0EnlistmentShim.Phase0Done(false);
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
				{
					throw;
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			finally
			{
				this.FinishEnlistment();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001AB10 File Offset: 0x00019F10
		public void Committed()
		{
			IEnlistmentShim enlistmentShim = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.Committed");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Committed);
			}
			lock (this)
			{
				if (!this.isSinglePhase || OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxEnlistment.OletxEnlistmentState.Committed;
				enlistmentShim = this.EnlistmentShim;
			}
			try
			{
				if (enlistmentShim != null)
				{
					enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.SinglePhase);
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
				{
					throw;
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			finally
			{
				this.FinishEnlistment();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.Committed");
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001AC54 File Offset: 0x0001A054
		public void Aborted()
		{
			this.Aborted(null);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001AC68 File Offset: 0x0001A068
		public void Aborted(Exception e)
		{
			IEnlistmentShim enlistmentShim = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.Aborted");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Aborted);
			}
			lock (this)
			{
				if (!this.isSinglePhase || OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxEnlistment.OletxEnlistmentState.Aborted;
				enlistmentShim = this.EnlistmentShim;
			}
			Interlocked.CompareExchange<Exception>(ref this.oletxTransaction.realOletxTransaction.innerException, e, null);
			try
			{
				if (enlistmentShim != null)
				{
					enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.Failed);
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
				{
					throw;
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			finally
			{
				this.FinishEnlistment();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.Aborted");
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001ADCC File Offset: 0x0001A1CC
		public void InDoubt()
		{
			this.InDoubt(null);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001ADE0 File Offset: 0x0001A1E0
		public void InDoubt(Exception e)
		{
			IEnlistmentShim enlistmentShim = null;
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.InDoubt");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.InDoubt);
			}
			lock (this)
			{
				if (!this.isSinglePhase || OletxEnlistment.OletxEnlistmentState.SinglePhaseCommitting != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxEnlistment.OletxEnlistmentState.InDoubt;
				enlistmentShim = this.EnlistmentShim;
			}
			RealOletxTransaction realOletxTransaction = this.oletxTransaction.realOletxTransaction;
			lock (realOletxTransaction)
			{
				if (this.oletxTransaction.realOletxTransaction.innerException == null)
				{
					this.oletxTransaction.realOletxTransaction.innerException = e;
				}
			}
			try
			{
				if (enlistmentShim != null)
				{
					enlistmentShim.PrepareRequestDone(OletxPrepareVoteType.InDoubt);
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
				{
					throw;
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			finally
			{
				this.FinishEnlistment();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxSinglePhaseEnlistment.InDoubt");
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001AF8C File Offset: 0x0001A38C
		public byte[] GetRecoveryInformation()
		{
			if (this.prepareInfoByteArray == null)
			{
				throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
			}
			return this.prepareInfoByteArray;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001AFC0 File Offset: 0x0001A3C0
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x0001AFD4 File Offset: 0x0001A3D4
		public InternalEnlistment InternalEnlistment
		{
			get
			{
				return this.internalEnlistment;
			}
			set
			{
				this.internalEnlistment = value;
			}
		}

		// Token: 0x040002C0 RID: 704
		private IEnlistmentShim enlistmentShim;

		// Token: 0x040002C1 RID: 705
		private IPhase0EnlistmentShim phase0Shim;

		// Token: 0x040002C2 RID: 706
		private bool canDoSinglePhase;

		// Token: 0x040002C3 RID: 707
		private IEnlistmentNotificationInternal iEnlistmentNotification;

		// Token: 0x040002C4 RID: 708
		private byte[] proxyPrepareInfoByteArray;

		// Token: 0x040002C5 RID: 709
		private OletxEnlistment.OletxEnlistmentState state;

		// Token: 0x040002C6 RID: 710
		private bool isSinglePhase;

		// Token: 0x040002C7 RID: 711
		private Guid transactionGuid = Guid.Empty;

		// Token: 0x040002C8 RID: 712
		internal IntPtr phase1Handle = IntPtr.Zero;

		// Token: 0x040002C9 RID: 713
		private bool fabricateRollback;

		// Token: 0x040002CA RID: 714
		private bool tmWentDown;

		// Token: 0x040002CB RID: 715
		private bool aborting;

		// Token: 0x040002CC RID: 716
		private byte[] prepareInfoByteArray;

		// Token: 0x020000DC RID: 220
		internal enum OletxEnlistmentState
		{
			// Token: 0x0400032F RID: 815
			Active,
			// Token: 0x04000330 RID: 816
			Phase0Preparing,
			// Token: 0x04000331 RID: 817
			Preparing,
			// Token: 0x04000332 RID: 818
			SinglePhaseCommitting,
			// Token: 0x04000333 RID: 819
			Prepared,
			// Token: 0x04000334 RID: 820
			Committing,
			// Token: 0x04000335 RID: 821
			Committed,
			// Token: 0x04000336 RID: 822
			Aborting,
			// Token: 0x04000337 RID: 823
			Aborted,
			// Token: 0x04000338 RID: 824
			InDoubt,
			// Token: 0x04000339 RID: 825
			Done
		}
	}
}
