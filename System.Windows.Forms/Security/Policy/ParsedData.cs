using System;
using System.Security.Cryptography.X509Certificates;

namespace System.Security.Policy
{
	// Token: 0x02000505 RID: 1285
	internal class ParsedData
	{
		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x001607B0 File Offset: 0x0015E9B0
		// (set) Token: 0x0600545B RID: 21595 RVA: 0x001607B8 File Offset: 0x0015E9B8
		public bool RequestsShellIntegration
		{
			get
			{
				return this.requestsShellIntegration;
			}
			set
			{
				this.requestsShellIntegration = value;
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x0600545C RID: 21596 RVA: 0x001607C1 File Offset: 0x0015E9C1
		// (set) Token: 0x0600545D RID: 21597 RVA: 0x001607C9 File Offset: 0x0015E9C9
		public X509Certificate2 Certificate
		{
			get
			{
				return this.certificate;
			}
			set
			{
				this.certificate = value;
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x001607D2 File Offset: 0x0015E9D2
		// (set) Token: 0x0600545F RID: 21599 RVA: 0x001607DA File Offset: 0x0015E9DA
		public string AppName
		{
			get
			{
				return this.appName;
			}
			set
			{
				this.appName = value;
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06005460 RID: 21600 RVA: 0x001607E3 File Offset: 0x0015E9E3
		// (set) Token: 0x06005461 RID: 21601 RVA: 0x001607EB File Offset: 0x0015E9EB
		public string AppPublisher
		{
			get
			{
				return this.appPublisher;
			}
			set
			{
				this.appPublisher = value;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x001607F4 File Offset: 0x0015E9F4
		// (set) Token: 0x06005463 RID: 21603 RVA: 0x001607FC File Offset: 0x0015E9FC
		public string AuthenticodedPublisher
		{
			get
			{
				return this.authenticodedPublisher;
			}
			set
			{
				this.authenticodedPublisher = value;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06005464 RID: 21604 RVA: 0x00160805 File Offset: 0x0015EA05
		// (set) Token: 0x06005465 RID: 21605 RVA: 0x0016080D File Offset: 0x0015EA0D
		public bool UseManifestForTrust
		{
			get
			{
				return this.disallowTrustOverride;
			}
			set
			{
				this.disallowTrustOverride = value;
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x00160816 File Offset: 0x0015EA16
		// (set) Token: 0x06005467 RID: 21607 RVA: 0x0016081E File Offset: 0x0015EA1E
		public string SupportUrl
		{
			get
			{
				return this.supportUrl;
			}
			set
			{
				this.supportUrl = value;
			}
		}

		// Token: 0x04003649 RID: 13897
		private bool requestsShellIntegration;

		// Token: 0x0400364A RID: 13898
		private string appName;

		// Token: 0x0400364B RID: 13899
		private string appPublisher;

		// Token: 0x0400364C RID: 13900
		private string supportUrl;

		// Token: 0x0400364D RID: 13901
		private string authenticodedPublisher;

		// Token: 0x0400364E RID: 13902
		private bool disallowTrustOverride;

		// Token: 0x0400364F RID: 13903
		private X509Certificate2 certificate;
	}
}
