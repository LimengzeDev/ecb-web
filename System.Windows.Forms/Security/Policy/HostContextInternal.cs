using System;

namespace System.Security.Policy
{
	// Token: 0x02000506 RID: 1286
	internal class HostContextInternal
	{
		// Token: 0x06005468 RID: 21608 RVA: 0x00160828 File Offset: 0x0015EA28
		public HostContextInternal(TrustManagerContext trustManagerContext)
		{
			if (trustManagerContext == null)
			{
				this.persist = true;
				return;
			}
			this.ignorePersistedDecision = trustManagerContext.IgnorePersistedDecision;
			this.noPrompt = trustManagerContext.NoPrompt;
			this.persist = trustManagerContext.Persist;
			this.previousAppId = trustManagerContext.PreviousApplicationIdentity;
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x06005469 RID: 21609 RVA: 0x00160876 File Offset: 0x0015EA76
		public bool IgnorePersistedDecision
		{
			get
			{
				return this.ignorePersistedDecision;
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x0600546A RID: 21610 RVA: 0x0016087E File Offset: 0x0015EA7E
		public bool NoPrompt
		{
			get
			{
				return this.noPrompt;
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x0600546B RID: 21611 RVA: 0x00160886 File Offset: 0x0015EA86
		public bool Persist
		{
			get
			{
				return this.persist;
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x0600546C RID: 21612 RVA: 0x0016088E File Offset: 0x0015EA8E
		public ApplicationIdentity PreviousAppId
		{
			get
			{
				return this.previousAppId;
			}
		}

		// Token: 0x04003650 RID: 13904
		private bool ignorePersistedDecision;

		// Token: 0x04003651 RID: 13905
		private bool noPrompt;

		// Token: 0x04003652 RID: 13906
		private bool persist;

		// Token: 0x04003653 RID: 13907
		private ApplicationIdentity previousAppId;
	}
}
