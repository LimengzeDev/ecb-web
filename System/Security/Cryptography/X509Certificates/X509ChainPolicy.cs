using System;
using System.Globalization;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000472 RID: 1138
	public sealed class X509ChainPolicy
	{
		// Token: 0x06002A3A RID: 10810 RVA: 0x000C0AAB File Offset: 0x000BECAB
		public X509ChainPolicy()
		{
			this.Reset();
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x000C0AB9 File Offset: 0x000BECB9
		public OidCollection ApplicationPolicy
		{
			get
			{
				return this.m_applicationPolicy;
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000C0AC1 File Offset: 0x000BECC1
		public OidCollection CertificatePolicy
		{
			get
			{
				return this.m_certificatePolicy;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000C0AC9 File Offset: 0x000BECC9
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x000C0AD1 File Offset: 0x000BECD1
		public X509RevocationMode RevocationMode
		{
			get
			{
				return this.m_revocationMode;
			}
			set
			{
				if (value < X509RevocationMode.NoCheck || value > X509RevocationMode.Offline)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				this.m_revocationMode = value;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000C0B0A File Offset: 0x000BED0A
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000C0B12 File Offset: 0x000BED12
		public X509RevocationFlag RevocationFlag
		{
			get
			{
				return this.m_revocationFlag;
			}
			set
			{
				if (value < X509RevocationFlag.EndCertificateOnly || value > X509RevocationFlag.ExcludeRoot)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				this.m_revocationFlag = value;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000C0B4B File Offset: 0x000BED4B
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000C0B53 File Offset: 0x000BED53
		public X509VerificationFlags VerificationFlags
		{
			get
			{
				return this.m_verificationFlags;
			}
			set
			{
				if (value < X509VerificationFlags.NoFlag || value > X509VerificationFlags.AllFlags)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
					{
						"value"
					}));
				}
				this.m_verificationFlags = value;
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000C0B90 File Offset: 0x000BED90
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000C0B98 File Offset: 0x000BED98
		public DateTime VerificationTime
		{
			get
			{
				return this.m_verificationTime;
			}
			set
			{
				this.m_verificationTime = value;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000C0BA1 File Offset: 0x000BEDA1
		// (set) Token: 0x06002A46 RID: 10822 RVA: 0x000C0BA9 File Offset: 0x000BEDA9
		public TimeSpan UrlRetrievalTimeout
		{
			get
			{
				return this.m_timeout;
			}
			set
			{
				this.m_timeout = value;
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000C0BB2 File Offset: 0x000BEDB2
		public X509Certificate2Collection ExtraStore
		{
			get
			{
				return this.m_extraStore;
			}
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x000C0BBC File Offset: 0x000BEDBC
		public void Reset()
		{
			this.m_applicationPolicy = new OidCollection();
			this.m_certificatePolicy = new OidCollection();
			this.m_revocationMode = X509RevocationMode.Online;
			this.m_revocationFlag = X509RevocationFlag.ExcludeRoot;
			this.m_verificationFlags = X509VerificationFlags.NoFlag;
			this.m_verificationTime = DateTime.Now;
			this.m_timeout = new TimeSpan(0, 0, 0);
			this.m_extraStore = new X509Certificate2Collection();
		}

		// Token: 0x04002601 RID: 9729
		private OidCollection m_applicationPolicy;

		// Token: 0x04002602 RID: 9730
		private OidCollection m_certificatePolicy;

		// Token: 0x04002603 RID: 9731
		private X509RevocationMode m_revocationMode;

		// Token: 0x04002604 RID: 9732
		private X509RevocationFlag m_revocationFlag;

		// Token: 0x04002605 RID: 9733
		private DateTime m_verificationTime;

		// Token: 0x04002606 RID: 9734
		private TimeSpan m_timeout;

		// Token: 0x04002607 RID: 9735
		private X509Certificate2Collection m_extraStore;

		// Token: 0x04002608 RID: 9736
		private X509VerificationFlags m_verificationFlags;
	}
}
