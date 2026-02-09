using System;

namespace System.Security.Policy
{
	// Token: 0x02000503 RID: 1283
	[Serializable]
	internal class ApplicationTrustExtraInfo
	{
		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06005454 RID: 21588 RVA: 0x00160681 File Offset: 0x0015E881
		// (set) Token: 0x06005455 RID: 21589 RVA: 0x00160689 File Offset: 0x0015E889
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

		// Token: 0x04003640 RID: 13888
		private bool requestsShellIntegration = true;
	}
}
