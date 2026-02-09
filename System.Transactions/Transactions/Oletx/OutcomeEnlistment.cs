using System;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D1 RID: 209
	internal sealed class OutcomeEnlistment
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001D66C File Offset: 0x0001CA6C
		internal Guid TransactionIdentifier
		{
			get
			{
				return this.txGuid;
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001D680 File Offset: 0x0001CA80
		internal OutcomeEnlistment()
		{
			this.haveIssuedOutcome = false;
			this.savedStatus = TransactionStatus.InDoubt;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001D6A4 File Offset: 0x0001CAA4
		internal void SetRealTransaction(RealOletxTransaction realTx)
		{
			bool flag = false;
			TransactionStatus transactionStatus = TransactionStatus.InDoubt;
			lock (this)
			{
				flag = this.haveIssuedOutcome;
				transactionStatus = this.savedStatus;
				if (!flag)
				{
					this.weakRealTransaction = new WeakReference(realTx);
					this.txGuid = realTx.TxGuid;
				}
			}
			if (flag)
			{
				realTx.FireOutcome(transactionStatus);
				if ((TransactionStatus.Aborted == transactionStatus || TransactionStatus.InDoubt == transactionStatus) && realTx.phase1EnlistVolatilementContainer != null)
				{
					realTx.phase1EnlistVolatilementContainer.OutcomeFromTransaction(transactionStatus);
				}
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001D738 File Offset: 0x0001CB38
		internal void UnregisterOutcomeCallback()
		{
			this.weakRealTransaction = null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001D74C File Offset: 0x0001CB4C
		private void InvokeOutcomeFunction(TransactionStatus status)
		{
			WeakReference weakReference = null;
			lock (this)
			{
				if (this.haveIssuedOutcome)
				{
					return;
				}
				this.haveIssuedOutcome = true;
				this.savedStatus = status;
				weakReference = this.weakRealTransaction;
			}
			if (weakReference != null)
			{
				RealOletxTransaction realOletxTransaction = weakReference.Target as RealOletxTransaction;
				if (realOletxTransaction != null)
				{
					realOletxTransaction.FireOutcome(status);
					if (realOletxTransaction.phase0EnlistVolatilementContainerList != null)
					{
						foreach (object obj in realOletxTransaction.phase0EnlistVolatilementContainerList)
						{
							OletxPhase0VolatileEnlistmentContainer oletxPhase0VolatileEnlistmentContainer = (OletxPhase0VolatileEnlistmentContainer)obj;
							oletxPhase0VolatileEnlistmentContainer.OutcomeFromTransaction(status);
						}
					}
					if ((TransactionStatus.Aborted == status || TransactionStatus.InDoubt == status) && realOletxTransaction.phase1EnlistVolatilementContainer != null)
					{
						realOletxTransaction.phase1EnlistVolatilementContainer.OutcomeFromTransaction(status);
					}
				}
				weakReference.Target = null;
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001D854 File Offset: 0x0001CC54
		internal bool TransactionIsInDoubt(RealOletxTransaction realTx)
		{
			return (realTx.committableTransaction == null || realTx.committableTransaction.CommitCalled) && realTx.UndecidedEnlistments == 0;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001D884 File Offset: 0x0001CC84
		internal void TMDown()
		{
			bool flag = true;
			RealOletxTransaction realOletxTransaction = null;
			lock (this)
			{
				if (this.weakRealTransaction != null)
				{
					realOletxTransaction = (this.weakRealTransaction.Target as RealOletxTransaction);
				}
			}
			if (realOletxTransaction != null)
			{
				RealOletxTransaction obj = realOletxTransaction;
				lock (obj)
				{
					flag = this.TransactionIsInDoubt(realOletxTransaction);
				}
			}
			if (flag)
			{
				this.InDoubt();
				return;
			}
			this.Aborted();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001D934 File Offset: 0x0001CD34
		public void Committed()
		{
			this.InvokeOutcomeFunction(TransactionStatus.Committed);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001D948 File Offset: 0x0001CD48
		public void Aborted()
		{
			this.InvokeOutcomeFunction(TransactionStatus.Aborted);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001D95C File Offset: 0x0001CD5C
		public void InDoubt()
		{
			this.InvokeOutcomeFunction(TransactionStatus.InDoubt);
		}

		// Token: 0x040002F8 RID: 760
		private WeakReference weakRealTransaction;

		// Token: 0x040002F9 RID: 761
		private Guid txGuid;

		// Token: 0x040002FA RID: 762
		private bool haveIssuedOutcome;

		// Token: 0x040002FB RID: 763
		private TransactionStatus savedStatus;
	}
}
