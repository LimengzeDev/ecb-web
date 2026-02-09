using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200046A RID: 1130
	public struct X509ChainStatus
	{
		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x000BFE53 File Offset: 0x000BE053
		// (set) Token: 0x06002A10 RID: 10768 RVA: 0x000BFE5B File Offset: 0x000BE05B
		public X509ChainStatusFlags Status
		{
			get
			{
				return this.m_status;
			}
			set
			{
				this.m_status = value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002A11 RID: 10769 RVA: 0x000BFE64 File Offset: 0x000BE064
		// (set) Token: 0x06002A12 RID: 10770 RVA: 0x000BFE7A File Offset: 0x000BE07A
		public string StatusInformation
		{
			get
			{
				if (this.m_statusInformation == null)
				{
					return string.Empty;
				}
				return this.m_statusInformation;
			}
			set
			{
				this.m_statusInformation = value;
			}
		}

		// Token: 0x040025DA RID: 9690
		private X509ChainStatusFlags m_status;

		// Token: 0x040025DB RID: 9691
		private string m_statusInformation;
	}
}
