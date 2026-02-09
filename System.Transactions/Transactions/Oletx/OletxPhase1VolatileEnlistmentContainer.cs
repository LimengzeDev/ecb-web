using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D6 RID: 214
	internal class OletxPhase1VolatileEnlistmentContainer : OletxVolatileEnlistmentContainer
	{
		// Token: 0x060005F7 RID: 1527 RVA: 0x0001F3EC File Offset: 0x0001E7EC
		internal OletxPhase1VolatileEnlistmentContainer(RealOletxTransaction realOletxTransaction)
		{
			this.voterBallotShim = null;
			this.realOletxTransaction = realOletxTransaction;
			this.phase = -1;
			this.outstandingNotifications = 0;
			this.incompleteDependentClones = 0;
			this.alreadyVoted = false;
			this.collectedVoteYes = true;
			this.enlistmentList = new ArrayList();
			realOletxTransaction.IncrementUndecidedEnlistments();
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001F44C File Offset: 0x0001E84C
		internal void AddEnlistment(OletxVolatileEnlistment enlistment)
		{
			lock (this)
			{
				if (-1 != this.phase)
				{
					throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TooLate"), null);
				}
				this.enlistmentList.Add(enlistment);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001F4C0 File Offset: 0x0001E8C0
		internal override void AddDependentClone()
		{
			lock (this)
			{
				if (-1 != this.phase)
				{
					throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceOletx"), null);
				}
				this.incompleteDependentClones++;
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001F52C File Offset: 0x0001E92C
		internal override void DependentCloneCompleted()
		{
			if (DiagnosticTrace.Verbose)
			{
				string methodName = string.Concat(new string[]
				{
					"OletxPhase1VolatileEnlistmentContainer.DependentCloneCompleted, outstandingNotifications = ",
					this.outstandingNotifications.ToString(CultureInfo.CurrentCulture),
					", incompleteDependentClones = ",
					this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture),
					", phase = ",
					this.phase.ToString(CultureInfo.CurrentCulture)
				});
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
			}
			lock (this)
			{
				this.incompleteDependentClones--;
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase1VolatileEnlistmentContainer.DependentCloneCompleted";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001F60C File Offset: 0x0001EA0C
		internal override void RollbackFromTransaction()
		{
			bool flag = false;
			IVoterBallotShim voterBallotShim = null;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase1VolatileEnlistmentContainer.RollbackFromTransaction, outstandingNotifications = " + this.outstandingNotifications.ToString(CultureInfo.CurrentCulture) + ", incompleteDependentClones = " + this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture);
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				if (1 == this.phase && 0 < this.outstandingNotifications)
				{
					this.alreadyVoted = true;
					flag = true;
					voterBallotShim = this.voterBallotShim;
				}
			}
			if (flag)
			{
				try
				{
					if (voterBallotShim != null)
					{
						voterBallotShim.Vote(false);
					}
					this.Aborted();
				}
				catch (COMException ex)
				{
					if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
					{
						throw;
					}
					lock (this)
					{
						if (1 == this.phase)
						{
							this.InDoubt();
						}
					}
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
				finally
				{
					HandleTable.FreeHandle(this.voterHandle);
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase1VolatileEnlistmentContainer.RollbackFromTransaction";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001F7B0 File Offset: 0x0001EBB0
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0001F7FC File Offset: 0x0001EBFC
		internal IVoterBallotShim VoterBallotShim
		{
			get
			{
				IVoterBallotShim result = null;
				lock (this)
				{
					result = this.voterBallotShim;
				}
				return result;
			}
			set
			{
				lock (this)
				{
					this.voterBallotShim = value;
				}
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001F844 File Offset: 0x0001EC44
		internal override void DecrementOutstandingNotifications(bool voteYes)
		{
			bool flag = false;
			IVoterBallotShim voterBallotShim = null;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase1VolatileEnlistmentContainer.DecrementOutstandingNotifications, outstandingNotifications = " + this.outstandingNotifications.ToString(CultureInfo.CurrentCulture) + ", incompleteDependentClones = " + this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture);
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				this.outstandingNotifications--;
				this.collectedVoteYes = (this.collectedVoteYes && voteYes);
				if (this.outstandingNotifications == 0)
				{
					if (1 == this.phase && !this.alreadyVoted)
					{
						flag = true;
						this.alreadyVoted = true;
						voterBallotShim = this.VoterBallotShim;
					}
					this.realOletxTransaction.DecrementUndecidedEnlistments();
				}
			}
			try
			{
				if (flag)
				{
					if (this.collectedVoteYes && !this.realOletxTransaction.Doomed)
					{
						if (voterBallotShim != null)
						{
							voterBallotShim.Vote(true);
						}
					}
					else
					{
						try
						{
							if (voterBallotShim != null)
							{
								voterBallotShim.Vote(false);
							}
							this.Aborted();
						}
						finally
						{
							HandleTable.FreeHandle(this.voterHandle);
						}
					}
				}
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_CONNECTION_DOWN != ex.ErrorCode && NativeMethods.XACT_E_TMNOTAVAILABLE != ex.ErrorCode)
				{
					throw;
				}
				lock (this)
				{
					if (1 == this.phase)
					{
						this.InDoubt();
					}
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase1VolatileEnlistmentContainer.DecrementOutstandingNotifications";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001FA38 File Offset: 0x0001EE38
		internal override void OutcomeFromTransaction(TransactionStatus outcome)
		{
			bool flag = false;
			bool flag2 = false;
			lock (this)
			{
				if (1 == this.phase && 0 < this.outstandingNotifications)
				{
					if (TransactionStatus.Aborted == outcome)
					{
						flag = true;
					}
					else if (TransactionStatus.InDoubt == outcome)
					{
						flag2 = true;
					}
				}
			}
			if (flag)
			{
				this.Aborted();
			}
			if (flag2)
			{
				this.InDoubt();
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001FAB0 File Offset: 0x0001EEB0
		internal override void Committed()
		{
			int num = 0;
			lock (this)
			{
				this.phase = 2;
				num = this.enlistmentList.Count;
			}
			for (int i = 0; i < num; i++)
			{
				OletxVolatileEnlistment oletxVolatileEnlistment = this.enlistmentList[i] as OletxVolatileEnlistment;
				if (oletxVolatileEnlistment == null)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				oletxVolatileEnlistment.Commit();
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001FB5C File Offset: 0x0001EF5C
		internal override void Aborted()
		{
			int num = 0;
			lock (this)
			{
				this.phase = 2;
				num = this.enlistmentList.Count;
			}
			for (int i = 0; i < num; i++)
			{
				OletxVolatileEnlistment oletxVolatileEnlistment = this.enlistmentList[i] as OletxVolatileEnlistment;
				if (oletxVolatileEnlistment == null)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				oletxVolatileEnlistment.Rollback();
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001FC08 File Offset: 0x0001F008
		internal override void InDoubt()
		{
			int num = 0;
			lock (this)
			{
				this.phase = 2;
				num = this.enlistmentList.Count;
			}
			for (int i = 0; i < num; i++)
			{
				OletxVolatileEnlistment oletxVolatileEnlistment = this.enlistmentList[i] as OletxVolatileEnlistment;
				if (oletxVolatileEnlistment == null)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				oletxVolatileEnlistment.InDoubt();
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001FCB4 File Offset: 0x0001F0B4
		internal void VoteRequest()
		{
			int num = 0;
			bool flag = false;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase1VolatileEnlistmentContainer.VoteRequest";
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				this.phase = 1;
				if (0 < this.incompleteDependentClones)
				{
					flag = true;
					this.outstandingNotifications = 1;
				}
				else
				{
					this.outstandingNotifications = this.enlistmentList.Count;
					num = this.enlistmentList.Count;
					if (num == 0)
					{
						this.outstandingNotifications = 1;
					}
				}
				this.realOletxTransaction.TooLateForEnlistments = true;
			}
			if (flag)
			{
				this.DecrementOutstandingNotifications(false);
			}
			else if (num == 0)
			{
				this.DecrementOutstandingNotifications(true);
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					OletxVolatileEnlistment oletxVolatileEnlistment = this.enlistmentList[i] as OletxVolatileEnlistment;
					if (oletxVolatileEnlistment == null)
					{
						if (DiagnosticTrace.Critical)
						{
							InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
						}
						throw new InvalidOperationException(SR.GetString("InternalError"));
					}
					oletxVolatileEnlistment.Prepare(this);
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase1VolatileEnlistmentContainer.VoteRequest";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x04000316 RID: 790
		private IVoterBallotShim voterBallotShim;

		// Token: 0x04000317 RID: 791
		internal IntPtr voterHandle = IntPtr.Zero;
	}
}
