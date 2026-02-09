using System;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005D3 RID: 1491
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class DesignerTransaction : IDisposable
	{
		// Token: 0x06003779 RID: 14201 RVA: 0x000EFB21 File Offset: 0x000EDD21
		protected DesignerTransaction() : this("")
		{
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x000EFB2E File Offset: 0x000EDD2E
		protected DesignerTransaction(string description)
		{
			this.desc = description;
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x0600377B RID: 14203 RVA: 0x000EFB3D File Offset: 0x000EDD3D
		public bool Canceled
		{
			get
			{
				return this.canceled;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x0600377C RID: 14204 RVA: 0x000EFB45 File Offset: 0x000EDD45
		public bool Committed
		{
			get
			{
				return this.committed;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x0600377D RID: 14205 RVA: 0x000EFB4D File Offset: 0x000EDD4D
		public string Description
		{
			get
			{
				return this.desc;
			}
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x000EFB55 File Offset: 0x000EDD55
		public void Cancel()
		{
			if (!this.canceled && !this.committed)
			{
				this.canceled = true;
				GC.SuppressFinalize(this);
				this.suppressedFinalization = true;
				this.OnCancel();
			}
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x000EFB81 File Offset: 0x000EDD81
		public void Commit()
		{
			if (!this.committed && !this.canceled)
			{
				this.committed = true;
				GC.SuppressFinalize(this);
				this.suppressedFinalization = true;
				this.OnCommit();
			}
		}

		// Token: 0x06003780 RID: 14208
		protected abstract void OnCancel();

		// Token: 0x06003781 RID: 14209
		protected abstract void OnCommit();

		// Token: 0x06003782 RID: 14210 RVA: 0x000EFBB0 File Offset: 0x000EDDB0
		~DesignerTransaction()
		{
			this.Dispose(false);
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x000EFBE0 File Offset: 0x000EDDE0
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			if (!this.suppressedFinalization)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x000EFBF7 File Offset: 0x000EDDF7
		protected virtual void Dispose(bool disposing)
		{
			this.Cancel();
		}

		// Token: 0x04002AD6 RID: 10966
		private bool committed;

		// Token: 0x04002AD7 RID: 10967
		private bool canceled;

		// Token: 0x04002AD8 RID: 10968
		private bool suppressedFinalization;

		// Token: 0x04002AD9 RID: 10969
		private string desc;
	}
}
