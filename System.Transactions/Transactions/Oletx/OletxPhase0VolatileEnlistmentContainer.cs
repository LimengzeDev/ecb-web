using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D5 RID: 213
	internal class OletxPhase0VolatileEnlistmentContainer : OletxVolatileEnlistmentContainer
	{
		// Token: 0x060005E8 RID: 1512 RVA: 0x0001E98C File Offset: 0x0001DD8C
		internal OletxPhase0VolatileEnlistmentContainer(RealOletxTransaction realOletxTransaction)
		{
			this.phase0EnlistmentShim = null;
			this.realOletxTransaction = realOletxTransaction;
			this.phase = -1;
			this.aborting = false;
			this.tmWentDown = false;
			this.outstandingNotifications = 0;
			this.incompleteDependentClones = 0;
			this.alreadyVoted = false;
			this.collectedVoteYes = true;
			this.enlistmentList = new ArrayList();
			realOletxTransaction.IncrementUndecidedEnlistments();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001E9F0 File Offset: 0x0001DDF0
		internal void TMDown()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPhase0VolatileEnlistmentContainer.TMDown");
			}
			this.tmWentDown = true;
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPhase0VolatileEnlistmentContainer.TMDown");
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001EA3C File Offset: 0x0001DE3C
		internal bool NewEnlistmentsAllowed
		{
			get
			{
				return -1 == this.phase;
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001EA54 File Offset: 0x0001DE54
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

		// Token: 0x060005EC RID: 1516 RVA: 0x0001EAC8 File Offset: 0x0001DEC8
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

		// Token: 0x060005ED RID: 1517 RVA: 0x0001EB34 File Offset: 0x0001DF34
		internal override void DependentCloneCompleted()
		{
			bool flag = false;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = string.Concat(new string[]
					{
						"OletxPhase0VolatileEnlistmentContainer.DependentCloneCompleted, outstandingNotifications = ",
						this.outstandingNotifications.ToString(CultureInfo.CurrentCulture),
						", incompleteDependentClones = ",
						this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture),
						", phase = ",
						this.phase.ToString(CultureInfo.CurrentCulture)
					});
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				this.incompleteDependentClones--;
				if (this.incompleteDependentClones == 0 && this.phase == 0)
				{
					this.outstandingNotifications++;
					flag = true;
				}
			}
			if (flag)
			{
				this.DecrementOutstandingNotifications(true);
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase0VolatileEnlistmentContainer.DependentCloneCompleted";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001EC44 File Offset: 0x0001E044
		internal override void RollbackFromTransaction()
		{
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase0VolatileEnlistmentContainer.RollbackFromTransaction, outstandingNotifications = " + this.outstandingNotifications.ToString(CultureInfo.CurrentCulture) + ", incompleteDependentClones = " + this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture);
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				if (this.phase == 0 && (0 < this.outstandingNotifications || 0 < this.incompleteDependentClones))
				{
					this.alreadyVoted = true;
					if (this.Phase0EnlistmentShim != null)
					{
						this.Phase0EnlistmentShim.Phase0Done(false);
					}
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase0VolatileEnlistmentContainer.RollbackFromTransaction";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001ED20 File Offset: 0x0001E120
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001ED6C File Offset: 0x0001E16C
		internal IPhase0EnlistmentShim Phase0EnlistmentShim
		{
			get
			{
				IPhase0EnlistmentShim result = null;
				lock (this)
				{
					result = this.phase0EnlistmentShim;
				}
				return result;
			}
			set
			{
				lock (this)
				{
					if (this.aborting || this.tmWentDown)
					{
						value.Phase0Done(false);
					}
					this.phase0EnlistmentShim = value;
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001EDCC File Offset: 0x0001E1CC
		internal override void DecrementOutstandingNotifications(bool voteYes)
		{
			bool flag = false;
			IPhase0EnlistmentShim phase0EnlistmentShim = null;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase0VolatileEnlistmentContainer.DecrementOutstandingNotifications, outstandingNotifications = " + this.outstandingNotifications.ToString(CultureInfo.CurrentCulture) + ", incompleteDependentClones = " + this.incompleteDependentClones.ToString(CultureInfo.CurrentCulture);
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				this.outstandingNotifications--;
				this.collectedVoteYes = (this.collectedVoteYes && voteYes);
				if (this.outstandingNotifications == 0 && this.incompleteDependentClones == 0)
				{
					if (this.phase == 0 && !this.alreadyVoted)
					{
						flag = true;
						this.alreadyVoted = true;
						phase0EnlistmentShim = this.phase0EnlistmentShim;
					}
					this.realOletxTransaction.DecrementUndecidedEnlistments();
				}
			}
			try
			{
				if (flag && phase0EnlistmentShim != null)
				{
					phase0EnlistmentShim.Phase0Done(this.collectedVoteYes && !this.realOletxTransaction.Doomed);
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
					this.phase0EnlistmentShim = null;
					if (DiagnosticTrace.Verbose)
					{
						ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), ex);
					}
				}
			}
			if (DiagnosticTrace.Verbose)
			{
				string methodName2 = "OletxPhase0VolatileEnlistmentContainer.DecrementOutstandingNotifications";
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001EF78 File Offset: 0x0001E378
		internal override void OutcomeFromTransaction(TransactionStatus outcome)
		{
			if (TransactionStatus.Committed == outcome)
			{
				this.Committed();
				return;
			}
			if (TransactionStatus.Aborted == outcome)
			{
				this.Aborted();
				return;
			}
			if (TransactionStatus.InDoubt == outcome)
			{
				this.InDoubt();
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001EFA8 File Offset: 0x0001E3A8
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

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001F054 File Offset: 0x0001E454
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

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001F100 File Offset: 0x0001E500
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

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001F1AC File Offset: 0x0001E5AC
		internal void Phase0Request(bool abortHint)
		{
			int num = 0;
			bool flag = false;
			lock (this)
			{
				if (DiagnosticTrace.Verbose)
				{
					string methodName = "OletxPhase0VolatileEnlistmentContainer.Phase0Request, abortHint = " + abortHint.ToString(CultureInfo.CurrentCulture) + ", phase = " + this.phase.ToString(CultureInfo.CurrentCulture);
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName);
				}
				this.aborting = abortHint;
				OletxCommittableTransaction committableTransaction = this.realOletxTransaction.committableTransaction;
				if (committableTransaction != null && !committableTransaction.CommitCalled)
				{
					flag = true;
					this.aborting = true;
				}
				if (2 != this.phase && -1 != this.phase)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPhase0VolatileEnlistmentContainer.Phase0Request, phase != -1");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				if (-1 == this.phase)
				{
					this.phase = 0;
				}
				if (this.aborting || this.tmWentDown || flag || 2 == this.phase)
				{
					if (this.phase0EnlistmentShim != null)
					{
						try
						{
							this.phase0EnlistmentShim.Phase0Done(false);
							this.alreadyVoted = true;
						}
						catch (COMException exception)
						{
							if (DiagnosticTrace.Verbose)
							{
								ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
							}
						}
					}
					return;
				}
				this.outstandingNotifications = this.enlistmentList.Count;
				num = this.enlistmentList.Count;
				if (num == 0)
				{
					this.outstandingNotifications = 1;
				}
			}
			if (num == 0)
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
				string methodName2 = "OletxPhase0VolatileEnlistmentContainer.Phase0Request, abortHint = " + abortHint.ToString(CultureInfo.CurrentCulture);
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), methodName2);
			}
		}

		// Token: 0x04000313 RID: 787
		private IPhase0EnlistmentShim phase0EnlistmentShim;

		// Token: 0x04000314 RID: 788
		private bool aborting;

		// Token: 0x04000315 RID: 789
		private bool tmWentDown;
	}
}
