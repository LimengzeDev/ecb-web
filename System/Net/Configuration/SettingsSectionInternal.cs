using System;
using System.Configuration;
using System.Net.Security;
using System.Net.Sockets;
using System.Threading;

namespace System.Net.Configuration
{
	// Token: 0x02000340 RID: 832
	internal sealed class SettingsSectionInternal
	{
		// Token: 0x06001DAF RID: 7599 RVA: 0x0008C4C8 File Offset: 0x0008A6C8
		internal SettingsSectionInternal(SettingsSection section)
		{
			if (section == null)
			{
				section = new SettingsSection();
			}
			this.alwaysUseCompletionPortsForConnect = section.Socket.AlwaysUseCompletionPortsForConnect;
			this.alwaysUseCompletionPortsForAccept = section.Socket.AlwaysUseCompletionPortsForAccept;
			this.checkCertificateName = section.ServicePointManager.CheckCertificateName;
			this.checkCertificateRevocationList = section.ServicePointManager.CheckCertificateRevocationList;
			this.dnsRefreshTimeout = section.ServicePointManager.DnsRefreshTimeout;
			this.ipProtectionLevel = section.Socket.IPProtectionLevel;
			this.ipv6Enabled = section.Ipv6.Enabled;
			this.enableDnsRoundRobin = section.ServicePointManager.EnableDnsRoundRobin;
			this.encryptionPolicy = section.ServicePointManager.EncryptionPolicy;
			this.expect100Continue = section.ServicePointManager.Expect100Continue;
			this.maximumUnauthorizedUploadLength = section.HttpWebRequest.MaximumUnauthorizedUploadLength;
			this.maximumResponseHeadersLength = section.HttpWebRequest.MaximumResponseHeadersLength;
			this.maximumErrorResponseLength = section.HttpWebRequest.MaximumErrorResponseLength;
			this.useUnsafeHeaderParsing = section.HttpWebRequest.UseUnsafeHeaderParsing;
			this.useNagleAlgorithm = section.ServicePointManager.UseNagleAlgorithm;
			this.autoConfigUrlRetryInterval = section.WebProxyScript.AutoConfigUrlRetryInterval;
			TimeSpan t = section.WebProxyScript.DownloadTimeout;
			this.downloadTimeout = ((t == TimeSpan.MaxValue || t == TimeSpan.Zero) ? -1 : ((int)t.TotalMilliseconds));
			this.performanceCountersEnabled = section.PerformanceCounters.Enabled;
			this.httpListenerUnescapeRequestUrl = section.HttpListener.UnescapeRequestUrl;
			this.httpListenerTimeouts = section.HttpListener.Timeouts.GetTimeouts();
			this.defaultCredentialsHandleCacheSize = section.WindowsAuthentication.DefaultCredentialsHandleCacheSize;
			WebUtilityElement webUtility = section.WebUtility;
			this.WebUtilityUnicodeDecodingConformance = webUtility.UnicodeDecodingConformance;
			this.WebUtilityUnicodeEncodingConformance = webUtility.UnicodeEncodingConformance;
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x0008C694 File Offset: 0x0008A894
		internal static SettingsSectionInternal Section
		{
			get
			{
				if (SettingsSectionInternal.s_settings == null)
				{
					object internalSyncObject = SettingsSectionInternal.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (SettingsSectionInternal.s_settings == null)
						{
							SettingsSectionInternal.s_settings = new SettingsSectionInternal((SettingsSection)PrivilegedConfigurationManager.GetSection(ConfigurationStrings.SettingsSectionPath));
						}
					}
				}
				return SettingsSectionInternal.s_settings;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x0008C704 File Offset: 0x0008A904
		private static object InternalSyncObject
		{
			get
			{
				if (SettingsSectionInternal.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref SettingsSectionInternal.s_InternalSyncObject, value, null);
				}
				return SettingsSectionInternal.s_InternalSyncObject;
			}
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0008C730 File Offset: 0x0008A930
		internal static SettingsSectionInternal GetSection()
		{
			return new SettingsSectionInternal((SettingsSection)PrivilegedConfigurationManager.GetSection(ConfigurationStrings.SettingsSectionPath));
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x0008C746 File Offset: 0x0008A946
		internal bool AlwaysUseCompletionPortsForAccept
		{
			get
			{
				return this.alwaysUseCompletionPortsForAccept;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x0008C74E File Offset: 0x0008A94E
		internal bool AlwaysUseCompletionPortsForConnect
		{
			get
			{
				return this.alwaysUseCompletionPortsForConnect;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x0008C756 File Offset: 0x0008A956
		internal int AutoConfigUrlRetryInterval
		{
			get
			{
				return this.autoConfigUrlRetryInterval;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x0008C75E File Offset: 0x0008A95E
		internal bool CheckCertificateName
		{
			get
			{
				return this.checkCertificateName;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x0008C766 File Offset: 0x0008A966
		// (set) Token: 0x06001DB8 RID: 7608 RVA: 0x0008C76E File Offset: 0x0008A96E
		internal bool CheckCertificateRevocationList
		{
			get
			{
				return this.checkCertificateRevocationList;
			}
			set
			{
				this.checkCertificateRevocationList = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x0008C777 File Offset: 0x0008A977
		// (set) Token: 0x06001DBA RID: 7610 RVA: 0x0008C77F File Offset: 0x0008A97F
		internal int DefaultCredentialsHandleCacheSize
		{
			get
			{
				return this.defaultCredentialsHandleCacheSize;
			}
			set
			{
				this.defaultCredentialsHandleCacheSize = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x0008C788 File Offset: 0x0008A988
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x0008C790 File Offset: 0x0008A990
		internal int DnsRefreshTimeout
		{
			get
			{
				return this.dnsRefreshTimeout;
			}
			set
			{
				this.dnsRefreshTimeout = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x0008C799 File Offset: 0x0008A999
		internal int DownloadTimeout
		{
			get
			{
				return this.downloadTimeout;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x0008C7A1 File Offset: 0x0008A9A1
		// (set) Token: 0x06001DBF RID: 7615 RVA: 0x0008C7A9 File Offset: 0x0008A9A9
		internal bool EnableDnsRoundRobin
		{
			get
			{
				return this.enableDnsRoundRobin;
			}
			set
			{
				this.enableDnsRoundRobin = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x0008C7B2 File Offset: 0x0008A9B2
		internal EncryptionPolicy EncryptionPolicy
		{
			get
			{
				return this.encryptionPolicy;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x0008C7BA File Offset: 0x0008A9BA
		// (set) Token: 0x06001DC2 RID: 7618 RVA: 0x0008C7C2 File Offset: 0x0008A9C2
		internal bool Expect100Continue
		{
			get
			{
				return this.expect100Continue;
			}
			set
			{
				this.expect100Continue = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x0008C7CB File Offset: 0x0008A9CB
		internal IPProtectionLevel IPProtectionLevel
		{
			get
			{
				return this.ipProtectionLevel;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x0008C7D3 File Offset: 0x0008A9D3
		internal bool Ipv6Enabled
		{
			get
			{
				return this.ipv6Enabled;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x0008C7DB File Offset: 0x0008A9DB
		// (set) Token: 0x06001DC6 RID: 7622 RVA: 0x0008C7E3 File Offset: 0x0008A9E3
		internal int MaximumResponseHeadersLength
		{
			get
			{
				return this.maximumResponseHeadersLength;
			}
			set
			{
				this.maximumResponseHeadersLength = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x0008C7EC File Offset: 0x0008A9EC
		internal int MaximumUnauthorizedUploadLength
		{
			get
			{
				return this.maximumUnauthorizedUploadLength;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x0008C7F4 File Offset: 0x0008A9F4
		// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x0008C7FC File Offset: 0x0008A9FC
		internal int MaximumErrorResponseLength
		{
			get
			{
				return this.maximumErrorResponseLength;
			}
			set
			{
				this.maximumErrorResponseLength = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x0008C805 File Offset: 0x0008AA05
		internal bool UseUnsafeHeaderParsing
		{
			get
			{
				return this.useUnsafeHeaderParsing;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x0008C80D File Offset: 0x0008AA0D
		// (set) Token: 0x06001DCC RID: 7628 RVA: 0x0008C815 File Offset: 0x0008AA15
		internal bool UseNagleAlgorithm
		{
			get
			{
				return this.useNagleAlgorithm;
			}
			set
			{
				this.useNagleAlgorithm = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x0008C81E File Offset: 0x0008AA1E
		internal bool PerformanceCountersEnabled
		{
			get
			{
				return this.performanceCountersEnabled;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x0008C826 File Offset: 0x0008AA26
		internal bool HttpListenerUnescapeRequestUrl
		{
			get
			{
				return this.httpListenerUnescapeRequestUrl;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x0008C82E File Offset: 0x0008AA2E
		internal long[] HttpListenerTimeouts
		{
			get
			{
				return this.httpListenerTimeouts;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x0008C836 File Offset: 0x0008AA36
		// (set) Token: 0x06001DD1 RID: 7633 RVA: 0x0008C83E File Offset: 0x0008AA3E
		internal UnicodeDecodingConformance WebUtilityUnicodeDecodingConformance { get; private set; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x0008C847 File Offset: 0x0008AA47
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x0008C84F File Offset: 0x0008AA4F
		internal UnicodeEncodingConformance WebUtilityUnicodeEncodingConformance { get; private set; }

		// Token: 0x04001C56 RID: 7254
		private static object s_InternalSyncObject;

		// Token: 0x04001C59 RID: 7257
		private static volatile SettingsSectionInternal s_settings;

		// Token: 0x04001C5A RID: 7258
		private bool alwaysUseCompletionPortsForAccept;

		// Token: 0x04001C5B RID: 7259
		private bool alwaysUseCompletionPortsForConnect;

		// Token: 0x04001C5C RID: 7260
		private bool checkCertificateName;

		// Token: 0x04001C5D RID: 7261
		private bool checkCertificateRevocationList;

		// Token: 0x04001C5E RID: 7262
		private int defaultCredentialsHandleCacheSize;

		// Token: 0x04001C5F RID: 7263
		private int autoConfigUrlRetryInterval;

		// Token: 0x04001C60 RID: 7264
		private int downloadTimeout;

		// Token: 0x04001C61 RID: 7265
		private int dnsRefreshTimeout;

		// Token: 0x04001C62 RID: 7266
		private bool enableDnsRoundRobin;

		// Token: 0x04001C63 RID: 7267
		private EncryptionPolicy encryptionPolicy;

		// Token: 0x04001C64 RID: 7268
		private bool expect100Continue;

		// Token: 0x04001C65 RID: 7269
		private IPProtectionLevel ipProtectionLevel;

		// Token: 0x04001C66 RID: 7270
		private bool ipv6Enabled;

		// Token: 0x04001C67 RID: 7271
		private int maximumResponseHeadersLength;

		// Token: 0x04001C68 RID: 7272
		private int maximumErrorResponseLength;

		// Token: 0x04001C69 RID: 7273
		private int maximumUnauthorizedUploadLength;

		// Token: 0x04001C6A RID: 7274
		private bool useUnsafeHeaderParsing;

		// Token: 0x04001C6B RID: 7275
		private bool useNagleAlgorithm;

		// Token: 0x04001C6C RID: 7276
		private bool performanceCountersEnabled;

		// Token: 0x04001C6D RID: 7277
		private bool httpListenerUnescapeRequestUrl;

		// Token: 0x04001C6E RID: 7278
		private long[] httpListenerTimeouts;
	}
}
