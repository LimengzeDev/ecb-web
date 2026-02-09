using System;

namespace System.Net.Configuration
{
	// Token: 0x02000345 RID: 837
	internal sealed class SmtpNetworkElementInternal
	{
		// Token: 0x06001E0B RID: 7691 RVA: 0x0008D1B8 File Offset: 0x0008B3B8
		internal SmtpNetworkElementInternal(SmtpNetworkElement element)
		{
			this.host = element.Host;
			this.port = element.Port;
			this.targetname = element.TargetName;
			this.clientDomain = element.ClientDomain;
			this.enableSsl = element.EnableSsl;
			if (element.DefaultCredentials)
			{
				this.credential = (NetworkCredential)CredentialCache.DefaultCredentials;
				return;
			}
			if (element.UserName != null && element.UserName.Length > 0)
			{
				this.credential = new NetworkCredential(element.UserName, element.Password);
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x0008D24D File Offset: 0x0008B44D
		internal NetworkCredential Credential
		{
			get
			{
				return this.credential;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x0008D255 File Offset: 0x0008B455
		internal string Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x0008D25D File Offset: 0x0008B45D
		internal string ClientDomain
		{
			get
			{
				return this.clientDomain;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x0008D265 File Offset: 0x0008B465
		internal int Port
		{
			get
			{
				return this.port;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x0008D26D File Offset: 0x0008B46D
		internal string TargetName
		{
			get
			{
				return this.targetname;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x0008D275 File Offset: 0x0008B475
		internal bool EnableSsl
		{
			get
			{
				return this.enableSsl;
			}
		}

		// Token: 0x04001C8C RID: 7308
		private string targetname;

		// Token: 0x04001C8D RID: 7309
		private string host;

		// Token: 0x04001C8E RID: 7310
		private string clientDomain;

		// Token: 0x04001C8F RID: 7311
		private int port;

		// Token: 0x04001C90 RID: 7312
		private NetworkCredential credential;

		// Token: 0x04001C91 RID: 7313
		private bool enableSsl;
	}
}
