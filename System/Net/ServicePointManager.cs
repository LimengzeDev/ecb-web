using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Net.Configuration;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000160 RID: 352
	public class ServicePointManager
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00042A0F File Offset: 0x00040C0F
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00042A2D File Offset: 0x00040C2D
		private static int InternalConnectionLimit
		{
			get
			{
				if (ServicePointManager.s_ConfigTable == null)
				{
					ServicePointManager.s_ConfigTable = ServicePointManager.ConfigTable;
				}
				return ServicePointManager.s_ConnectionLimit;
			}
			set
			{
				if (ServicePointManager.s_ConfigTable == null)
				{
					ServicePointManager.s_ConfigTable = ServicePointManager.ConfigTable;
				}
				ServicePointManager.s_UserChangedLimit = true;
				ServicePointManager.s_ConnectionLimit = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00042A54 File Offset: 0x00040C54
		private static int PersistentConnectionLimit
		{
			get
			{
				if (ComNetOS.IsAspNetServer)
				{
					return 10;
				}
				return 2;
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00042A64 File Offset: 0x00040C64
		[Conditional("DEBUG")]
		internal static void DebugMembers(int requestHash)
		{
			try
			{
				foreach (object obj in ServicePointManager.s_ServicePointTable)
				{
					WeakReference weakReference = (WeakReference)obj;
					if (weakReference != null && weakReference.IsAlive)
					{
						ServicePoint servicePoint = (ServicePoint)weakReference.Target;
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00042B04 File Offset: 0x00040D04
		private static Hashtable ConfigTable
		{
			get
			{
				if (ServicePointManager.s_ConfigTable == null)
				{
					Hashtable obj = ServicePointManager.s_ServicePointTable;
					lock (obj)
					{
						if (ServicePointManager.s_ConfigTable == null)
						{
							ConnectionManagementSectionInternal section = ConnectionManagementSectionInternal.GetSection();
							Hashtable hashtable = null;
							if (section != null)
							{
								hashtable = section.ConnectionManagement;
							}
							if (hashtable == null)
							{
								hashtable = new Hashtable();
							}
							if (hashtable.ContainsKey("*"))
							{
								int num = (int)hashtable["*"];
								if (num < 1)
								{
									num = ServicePointManager.PersistentConnectionLimit;
								}
								ServicePointManager.s_ConnectionLimit = num;
							}
							ServicePointManager.s_ConfigTable = hashtable;
						}
					}
				}
				return ServicePointManager.s_ConfigTable;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00042BB0 File Offset: 0x00040DB0
		internal static TimerThread.Callback IdleServicePointTimeoutDelegate
		{
			get
			{
				return ServicePointManager.s_IdleServicePointTimeoutDelegate;
			}
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00042BB8 File Offset: 0x00040DB8
		private static void IdleServicePointTimeoutCallback(TimerThread.Timer timer, int timeNoticed, object context)
		{
			ServicePoint servicePoint = (ServicePoint)context;
			if (Logging.On)
			{
				Logging.PrintInfo(Logging.Web, SR.GetString("net_log_closed_idle", new object[]
				{
					"ServicePoint",
					servicePoint.GetHashCode()
				}));
			}
			Hashtable obj = ServicePointManager.s_ServicePointTable;
			lock (obj)
			{
				ServicePointManager.s_ServicePointTable.Remove(servicePoint.LookupString);
			}
			servicePoint.ReleaseAllConnectionGroups();
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00042C48 File Offset: 0x00040E48
		private ServicePointManager()
		{
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00042C50 File Offset: 0x00040E50
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x00042C5C File Offset: 0x00040E5C
		public static SecurityProtocolType SecurityProtocol
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_SecurityProtocolType;
			}
			set
			{
				ServicePointManager.EnsureConfigurationLoaded();
				ServicePointManager.ValidateSecurityProtocol(value);
				ServicePointManager.s_SecurityProtocolType = value;
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00042C70 File Offset: 0x00040E70
		private static void ValidateSecurityProtocol(SecurityProtocolType value)
		{
			SecurityProtocolType securityProtocolType = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
			if ((value & ~(securityProtocolType != SecurityProtocolType.SystemDefault)) != SecurityProtocolType.SystemDefault)
			{
				throw new NotSupportedException(SR.GetString("net_securityprotocolnotsupported"));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00042C99 File Offset: 0x00040E99
		internal static bool DisableStrongCrypto
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_disableStrongCrypto;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00042CA5 File Offset: 0x00040EA5
		internal static bool DisableSystemDefaultTlsVersions
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_disableSystemDefaultTlsVersions;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00042CB1 File Offset: 0x00040EB1
		internal static bool DisableSendAuxRecord
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_disableSendAuxRecord;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00042CBD File Offset: 0x00040EBD
		internal static bool DisableCertificateEKUs
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_disableCertificateEKUs;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00042CC9 File Offset: 0x00040EC9
		internal static SslProtocols DefaultSslProtocols
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_defaultSslProtocols;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00042CD5 File Offset: 0x00040ED5
		internal static bool UseHttpPipeliningAndBufferPooling
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_useHttpPipeliningAndBufferPooling;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00042CE1 File Offset: 0x00040EE1
		internal static bool UseSafeSynchronousClose
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_useSafeSynchronousClose;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00042CED File Offset: 0x00040EED
		internal static bool UseStrictRfcInterimResponseHandling
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_useStrictRfcInterimResponseHandling;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00042CF9 File Offset: 0x00040EF9
		internal static bool AllowDangerousUnicodeDecompositions
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_allowDangerousUnicodeDecompositions;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00042D05 File Offset: 0x00040F05
		internal static bool UseStrictIPv6AddressParsing
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_useStrictIPv6AddressParsing;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00042D11 File Offset: 0x00040F11
		internal static bool AllowAllUriEncodingExpansion
		{
			get
			{
				ServicePointManager.EnsureConfigurationLoaded();
				return ServicePointManager.s_allowAllUriEncodingExpansion;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00042D1D File Offset: 0x00040F1D
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00042D24 File Offset: 0x00040F24
		public static int MaxServicePoints
		{
			get
			{
				return ServicePointManager.s_MaxServicePoints;
			}
			set
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				if (!ValidationHelper.ValidateRange(value, 0, 2147483647))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				ServicePointManager.s_MaxServicePoints = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00042D4F File Offset: 0x00040F4F
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00042D56 File Offset: 0x00040F56
		public static int DefaultConnectionLimit
		{
			get
			{
				return ServicePointManager.InternalConnectionLimit;
			}
			set
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				if (value > 0)
				{
					ServicePointManager.InternalConnectionLimit = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", SR.GetString("net_toosmall"));
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00042D81 File Offset: 0x00040F81
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x00042D90 File Offset: 0x00040F90
		public static int MaxServicePointIdleTime
		{
			get
			{
				return ServicePointManager.s_ServicePointIdlingQueue.Duration;
			}
			set
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				if (!ValidationHelper.ValidateRange(value, -1, 2147483647))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (ServicePointManager.s_ServicePointIdlingQueue.Duration != value)
				{
					ServicePointManager.s_ServicePointIdlingQueue = TimerThread.GetOrCreateQueue(value);
				}
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x00042DDC File Offset: 0x00040FDC
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x00042DE8 File Offset: 0x00040FE8
		public static bool UseNagleAlgorithm
		{
			get
			{
				return SettingsSectionInternal.Section.UseNagleAlgorithm;
			}
			set
			{
				SettingsSectionInternal.Section.UseNagleAlgorithm = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x00042DF5 File Offset: 0x00040FF5
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x00042E01 File Offset: 0x00041001
		public static bool Expect100Continue
		{
			get
			{
				return SettingsSectionInternal.Section.Expect100Continue;
			}
			set
			{
				SettingsSectionInternal.Section.Expect100Continue = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x00042E0E File Offset: 0x0004100E
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x00042E1A File Offset: 0x0004101A
		public static bool EnableDnsRoundRobin
		{
			get
			{
				return SettingsSectionInternal.Section.EnableDnsRoundRobin;
			}
			set
			{
				SettingsSectionInternal.Section.EnableDnsRoundRobin = value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00042E27 File Offset: 0x00041027
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x00042E33 File Offset: 0x00041033
		public static int DnsRefreshTimeout
		{
			get
			{
				return SettingsSectionInternal.Section.DnsRefreshTimeout;
			}
			set
			{
				if (value < -1)
				{
					SettingsSectionInternal.Section.DnsRefreshTimeout = -1;
					return;
				}
				SettingsSectionInternal.Section.DnsRefreshTimeout = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00042E50 File Offset: 0x00041050
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00042E57 File Offset: 0x00041057
		[Obsolete("CertificatePolicy is obsoleted for this type, please use ServerCertificateValidationCallback instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public static ICertificatePolicy CertificatePolicy
		{
			get
			{
				return ServicePointManager.GetLegacyCertificatePolicy();
			}
			set
			{
				ExceptionHelper.UnmanagedPermission.Demand();
				ServicePointManager.s_CertPolicyValidationCallback = new CertPolicyValidationCallback(value);
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00042E70 File Offset: 0x00041070
		internal static ICertificatePolicy GetLegacyCertificatePolicy()
		{
			if (ServicePointManager.s_CertPolicyValidationCallback == null)
			{
				return null;
			}
			return ServicePointManager.s_CertPolicyValidationCallback.CertificatePolicy;
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00042E89 File Offset: 0x00041089
		internal static CertPolicyValidationCallback CertPolicyValidationCallback
		{
			get
			{
				return ServicePointManager.s_CertPolicyValidationCallback;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00042E92 File Offset: 0x00041092
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00042EAB File Offset: 0x000410AB
		public static RemoteCertificateValidationCallback ServerCertificateValidationCallback
		{
			get
			{
				if (ServicePointManager.s_ServerCertValidationCallback == null)
				{
					return null;
				}
				return ServicePointManager.s_ServerCertValidationCallback.ValidationCallback;
			}
			set
			{
				ExceptionHelper.InfrastructurePermission.Demand();
				if (value == null)
				{
					ServicePointManager.s_ServerCertValidationCallback = null;
					return;
				}
				ServicePointManager.s_ServerCertValidationCallback = new ServerCertValidationCallback(value);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00042ED0 File Offset: 0x000410D0
		internal static ServerCertValidationCallback ServerCertValidationCallback
		{
			get
			{
				return ServicePointManager.s_ServerCertValidationCallback;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00042ED9 File Offset: 0x000410D9
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00042EE0 File Offset: 0x000410E0
		public static bool ReusePort
		{
			get
			{
				return ServicePointManager.s_reusePort;
			}
			set
			{
				ServicePointManager.s_reusePort = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00042EE8 File Offset: 0x000410E8
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00042EEF File Offset: 0x000410EF
		internal static bool? ReusePortSupported
		{
			get
			{
				return ServicePointManager.s_reusePortSupported;
			}
			set
			{
				ServicePointManager.s_reusePortSupported = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00042EF7 File Offset: 0x000410F7
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x00042F03 File Offset: 0x00041103
		public static bool CheckCertificateRevocationList
		{
			get
			{
				return SettingsSectionInternal.Section.CheckCertificateRevocationList;
			}
			set
			{
				ExceptionHelper.UnmanagedPermission.Demand();
				SettingsSectionInternal.Section.CheckCertificateRevocationList = value;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00042F1A File Offset: 0x0004111A
		public static EncryptionPolicy EncryptionPolicy
		{
			get
			{
				return SettingsSectionInternal.Section.EncryptionPolicy;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00042F26 File Offset: 0x00041126
		internal static bool CheckCertificateName
		{
			get
			{
				return SettingsSectionInternal.Section.CheckCertificateName;
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00042F34 File Offset: 0x00041134
		internal static string MakeQueryString(Uri address)
		{
			if (address.IsDefaultPort)
			{
				return address.Scheme + "://" + address.DnsSafeHost;
			}
			return string.Concat(new string[]
			{
				address.Scheme,
				"://",
				address.DnsSafeHost,
				":",
				address.Port.ToString()
			});
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00042F9E File Offset: 0x0004119E
		internal static string MakeQueryString(Uri address1, bool isProxy)
		{
			if (isProxy)
			{
				return ServicePointManager.MakeQueryString(address1) + "://proxy";
			}
			return ServicePointManager.MakeQueryString(address1);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x00042FBA File Offset: 0x000411BA
		public static ServicePoint FindServicePoint(Uri address)
		{
			return ServicePointManager.FindServicePoint(address, null);
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00042FC4 File Offset: 0x000411C4
		public static ServicePoint FindServicePoint(string uriString, IWebProxy proxy)
		{
			Uri address = new Uri(uriString);
			return ServicePointManager.FindServicePoint(address, proxy);
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00042FE0 File Offset: 0x000411E0
		public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
		{
			HttpAbortDelegate httpAbortDelegate = null;
			int num = 0;
			ProxyChain proxyChain;
			return ServicePointManager.FindServicePoint(address, proxy, out proxyChain, ref httpAbortDelegate, ref num);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00043000 File Offset: 0x00041200
		internal static ServicePoint FindServicePoint(Uri address, IWebProxy proxy, out ProxyChain chain, ref HttpAbortDelegate abortDelegate, ref int abortState)
		{
			if (address == null)
			{
				throw new ArgumentNullException("address");
			}
			bool isProxyServicePoint = false;
			chain = null;
			Uri uri = null;
			if (proxy != null && !address.IsLoopback)
			{
				IAutoWebProxy autoWebProxy = proxy as IAutoWebProxy;
				if (autoWebProxy != null)
				{
					chain = autoWebProxy.GetProxies(address);
					abortDelegate = chain.HttpAbortDelegate;
					try
					{
						Thread.MemoryBarrier();
						if (abortState != 0)
						{
							Exception ex = new WebException(NetRes.GetWebStatusString(WebExceptionStatus.RequestCanceled), WebExceptionStatus.RequestCanceled);
							throw ex;
						}
						chain.Enumerator.MoveNext();
						uri = chain.Enumerator.Current;
						goto IL_8E;
					}
					finally
					{
						abortDelegate = null;
					}
				}
				if (!proxy.IsBypassed(address))
				{
					uri = proxy.GetProxy(address);
				}
				IL_8E:
				if (uri != null)
				{
					address = uri;
					isProxyServicePoint = true;
				}
			}
			return ServicePointManager.FindServicePointHelper(address, isProxyServicePoint);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000430C4 File Offset: 0x000412C4
		internal static ServicePoint FindServicePoint(ProxyChain chain)
		{
			if (!chain.Enumerator.MoveNext())
			{
				return null;
			}
			Uri uri = chain.Enumerator.Current;
			return ServicePointManager.FindServicePointHelper((uri == null) ? chain.Destination : uri, uri != null);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0004310C File Offset: 0x0004130C
		private static ServicePoint FindServicePointHelper(Uri address, bool isProxyServicePoint)
		{
			if (isProxyServicePoint && address.Scheme != Uri.UriSchemeHttp)
			{
				Exception ex = new NotSupportedException(SR.GetString("net_proxyschemenotsupported", new object[]
				{
					address.Scheme
				}));
				throw ex;
			}
			string text = ServicePointManager.MakeQueryString(address, isProxyServicePoint);
			ServicePoint servicePoint = null;
			Hashtable obj = ServicePointManager.s_ServicePointTable;
			lock (obj)
			{
				WeakReference weakReference = ServicePointManager.s_ServicePointTable[text] as WeakReference;
				if (weakReference != null)
				{
					servicePoint = (ServicePoint)weakReference.Target;
				}
				if (servicePoint == null)
				{
					if (ServicePointManager.s_MaxServicePoints > 0 && ServicePointManager.s_ServicePointTable.Count >= ServicePointManager.s_MaxServicePoints)
					{
						Exception ex2 = new InvalidOperationException(SR.GetString("net_maxsrvpoints"));
						throw ex2;
					}
					int defaultConnectionLimit = ServicePointManager.InternalConnectionLimit;
					string key = ServicePointManager.MakeQueryString(address);
					bool userChangedLimit = ServicePointManager.s_UserChangedLimit;
					if (ServicePointManager.ConfigTable.ContainsKey(key))
					{
						defaultConnectionLimit = (int)ServicePointManager.ConfigTable[key];
						userChangedLimit = true;
					}
					servicePoint = new ServicePoint(address, ServicePointManager.s_ServicePointIdlingQueue, defaultConnectionLimit, text, userChangedLimit, isProxyServicePoint);
					weakReference = new WeakReference(servicePoint);
					ServicePointManager.s_ServicePointTable[text] = weakReference;
				}
			}
			return servicePoint;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00043248 File Offset: 0x00041448
		internal static ServicePoint FindServicePoint(string host, int port)
		{
			if (host == null)
			{
				throw new ArgumentNullException("address");
			}
			bool proxyServicePoint = false;
			string text = "ByHost:" + host + ":" + port.ToString(CultureInfo.InvariantCulture);
			ServicePoint servicePoint = null;
			Hashtable obj = ServicePointManager.s_ServicePointTable;
			lock (obj)
			{
				WeakReference weakReference = ServicePointManager.s_ServicePointTable[text] as WeakReference;
				if (weakReference != null)
				{
					servicePoint = (ServicePoint)weakReference.Target;
				}
				if (servicePoint == null)
				{
					if (ServicePointManager.s_MaxServicePoints > 0 && ServicePointManager.s_ServicePointTable.Count >= ServicePointManager.s_MaxServicePoints)
					{
						Exception ex = new InvalidOperationException(SR.GetString("net_maxsrvpoints"));
						throw ex;
					}
					int defaultConnectionLimit = ServicePointManager.InternalConnectionLimit;
					bool userChangedLimit = ServicePointManager.s_UserChangedLimit;
					string key = host + ":" + port.ToString(CultureInfo.InvariantCulture);
					if (ServicePointManager.ConfigTable.ContainsKey(key))
					{
						defaultConnectionLimit = (int)ServicePointManager.ConfigTable[key];
						userChangedLimit = true;
					}
					servicePoint = new ServicePoint(host, port, ServicePointManager.s_ServicePointIdlingQueue, defaultConnectionLimit, text, userChangedLimit, proxyServicePoint);
					weakReference = new WeakReference(servicePoint);
					ServicePointManager.s_ServicePointTable[text] = weakReference;
				}
			}
			return servicePoint;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00043384 File Offset: 0x00041584
		[FriendAccessAllowed]
		internal static void CloseConnectionGroups(string connectionGroupName)
		{
			Hashtable obj = ServicePointManager.s_ServicePointTable;
			lock (obj)
			{
				foreach (object obj2 in ServicePointManager.s_ServicePointTable)
				{
					WeakReference weakReference = ((DictionaryEntry)obj2).Value as WeakReference;
					if (weakReference != null)
					{
						ServicePoint servicePoint = (ServicePoint)weakReference.Target;
						if (servicePoint != null)
						{
							servicePoint.CloseConnectionGroupInternal(connectionGroupName);
						}
					}
				}
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0004342C File Offset: 0x0004162C
		public static void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
		{
			if (!enabled)
			{
				ServicePointManager.s_UseTcpKeepAlive = false;
				ServicePointManager.s_TcpKeepAliveTime = 0;
				ServicePointManager.s_TcpKeepAliveInterval = 0;
				return;
			}
			ServicePointManager.s_UseTcpKeepAlive = true;
			if (keepAliveTime <= 0)
			{
				throw new ArgumentOutOfRangeException("keepAliveTime");
			}
			if (keepAliveInterval <= 0)
			{
				throw new ArgumentOutOfRangeException("keepAliveInterval");
			}
			ServicePointManager.s_TcpKeepAliveTime = keepAliveTime;
			ServicePointManager.s_TcpKeepAliveInterval = keepAliveInterval;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0004348C File Offset: 0x0004168C
		private static void LoadConfiguration()
		{
			ServicePointManager.s_reusePort = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadReusePortConfiguration), false);
			ServicePointManager.s_useHttpPipeliningAndBufferPooling = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadUseHttpPipeliningAndBufferPoolingConfiguration), true);
			ServicePointManager.s_useSafeSynchronousClose = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadUseSafeSynchronousClose), true);
			ServicePointManager.s_useStrictRfcInterimResponseHandling = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadUseStrictRfcInterimResponseHandlingConfiguration), true);
			ServicePointManager.s_allowDangerousUnicodeDecompositions = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadAllowDangerousUnicodeDecompositionsConfiguration), false);
			ServicePointManager.s_useStrictIPv6AddressParsing = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadUseStrictIPv6AddressParsingConfiguration), true);
			ServicePointManager.s_allowAllUriEncodingExpansion = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadAllowAllUriEncodingExpansionConfiguration), false);
			ServicePointManager.s_disableStrongCrypto = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadDisableStrongCryptoConfiguration), true);
			ServicePointManager.s_disableSendAuxRecord = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadDisableSendAuxRecordConfiguration), false);
			ServicePointManager.s_disableSystemDefaultTlsVersions = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadDisableSystemDefaultTlsVersionsConfiguration), true);
			ServicePointManager.s_disableCertificateEKUs = ServicePointManager.TryInitialize<bool>(new Func<bool, bool>(ServicePointManager.LoadDisableCertificateEKUsConfiguration), false);
			ServicePointManager.s_defaultSslProtocols = ServicePointManager.TryInitialize<SslProtocols>(new Func<SslProtocols, SslProtocols>(ServicePointManager.LoadSecureProtocolConfiguration), SslProtocols.Default);
			ServicePointManager.s_SecurityProtocolType = (SecurityProtocolType)ServicePointManager.s_defaultSslProtocols;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000435BC File Offset: 0x000417BC
		private static bool LoadDisableStrongCryptoConfiguration(bool disable)
		{
			if (LocalAppContextSwitches.DontEnableSchUseStrongCrypto)
			{
				int num = RegistryConfiguration.GlobalConfigReadInt("SchUseStrongCrypto", 0);
				disable = (num != 1);
			}
			else
			{
				int num = RegistryConfiguration.GlobalConfigReadInt("SchUseStrongCrypto", 1);
				disable = (num == 0);
			}
			return disable;
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000435FC File Offset: 0x000417FC
		private static bool LoadDisableSendAuxRecordConfiguration(bool disable)
		{
			return LocalAppContextSwitches.DontEnableSchSendAuxRecord || RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.SchSendAuxRecord", 1) == 0 || RegistryConfiguration.GlobalConfigReadInt("SchSendAuxRecord", 1) == 0 || disable;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00043638 File Offset: 0x00041838
		private static bool LoadDisableSystemDefaultTlsVersionsConfiguration(bool disable)
		{
			if (LocalAppContextSwitches.DontEnableSystemDefaultTlsVersions)
			{
				int num = RegistryConfiguration.GlobalConfigReadInt("SystemDefaultTlsVersions", 0);
				disable = (num != 1);
			}
			else
			{
				int num2 = RegistryConfiguration.GlobalConfigReadInt("SystemDefaultTlsVersions", 1);
				disable = (num2 == 0);
			}
			if (!disable)
			{
				int num3 = RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.SystemDefaultTlsVersions", 1);
				disable = (num3 != 1);
			}
			return disable;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00043690 File Offset: 0x00041890
		private static SslProtocols LoadSecureProtocolConfiguration(SslProtocols defaultValue)
		{
			if (!ServicePointManager.s_disableSystemDefaultTlsVersions)
			{
				defaultValue = SslProtocols.None;
			}
			else if (!ServicePointManager.s_disableStrongCrypto)
			{
				defaultValue = (SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12 | SslProtocols.Tls13);
			}
			else
			{
				defaultValue = SslProtocols.Default;
			}
			if (!ServicePointManager.s_disableStrongCrypto || !ServicePointManager.s_disableSystemDefaultTlsVersions)
			{
				string value = RegistryConfiguration.AppConfigReadString("System.Net.ServicePointManager.SecurityProtocol", null);
				SecurityProtocolType securityProtocolType;
				if (Enum.TryParse<SecurityProtocolType>(value, out securityProtocolType))
				{
					ServicePointManager.ValidateSecurityProtocol(securityProtocolType);
					defaultValue = (SslProtocols)securityProtocolType;
				}
			}
			return defaultValue;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000436F0 File Offset: 0x000418F0
		private static bool LoadReusePortConfiguration(bool reusePortInternal)
		{
			int num = RegistryConfiguration.GlobalConfigReadInt("HWRPortReuseOnSocketBind", 0);
			if (num == 1)
			{
				if (Logging.On)
				{
					Logging.PrintInfo(Logging.Web, typeof(ServicePointManager), SR.GetString("net_log_set_socketoption_reuseport_default_on"));
				}
				reusePortInternal = true;
			}
			return reusePortInternal;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00043738 File Offset: 0x00041938
		private static bool LoadDisableCertificateEKUsConfiguration(bool disable)
		{
			return LocalAppContextSwitches.DontCheckCertificateEKUs || RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.RequireCertificateEKUs", 1) == 0 || RegistryConfiguration.GlobalConfigReadInt("RequireCertificateEKUs", 1) == 0 || disable;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00043774 File Offset: 0x00041974
		private static bool LoadUseHttpPipeliningAndBufferPoolingConfiguration(bool useFeature)
		{
			return RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.UseHttpPipeliningAndBufferPooling", 1) != 0 && RegistryConfiguration.GlobalConfigReadInt("UseHttpPipeliningAndBufferPooling", 1) != 0 && useFeature;
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x000437A4 File Offset: 0x000419A4
		private static bool LoadUseSafeSynchronousClose(bool useFeature)
		{
			return RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.UseSafeSynchronousClose", 1) != 0 && RegistryConfiguration.GlobalConfigReadInt("UseSafeSynchronousClose", 1) != 0 && useFeature;
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x000437D4 File Offset: 0x000419D4
		private static bool LoadUseStrictRfcInterimResponseHandlingConfiguration(bool useFeature)
		{
			return RegistryConfiguration.AppConfigReadInt("System.Net.ServicePointManager.UseStrictRfcInterimResponseHandling", 1) != 0 && RegistryConfiguration.GlobalConfigReadInt("UseStrictRfcInterimResponseHandling", 1) != 0 && useFeature;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00043804 File Offset: 0x00041A04
		private static bool LoadAllowDangerousUnicodeDecompositionsConfiguration(bool useFeature)
		{
			int num = RegistryConfiguration.AppConfigReadInt("System.Uri.AllowDangerousUnicodeDecompositions", 0);
			if (num == 1)
			{
				return true;
			}
			num = RegistryConfiguration.GlobalConfigReadInt("AllowDangerousUnicodeDecompositions", 0);
			return num == 1 || useFeature;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00043838 File Offset: 0x00041A38
		private static bool LoadUseStrictIPv6AddressParsingConfiguration(bool useFeature)
		{
			return RegistryConfiguration.AppConfigReadInt("System.Uri.UseStrictIPv6AddressParsing", 1) != 0 && RegistryConfiguration.GlobalConfigReadInt("UseStrictIPv6AddressParsing", 1) != 0 && useFeature;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00043868 File Offset: 0x00041A68
		private static bool LoadAllowAllUriEncodingExpansionConfiguration(bool useFeature)
		{
			int num = RegistryConfiguration.AppConfigReadInt("System.Uri.AllowAllUriEncodingExpansion", 0);
			if (num == 1)
			{
				return true;
			}
			num = RegistryConfiguration.GlobalConfigReadInt("AllowAllUriEncodingExpansion", 0);
			return num == 1 || useFeature;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0004389C File Offset: 0x00041A9C
		private static void EnsureConfigurationLoaded()
		{
			if (ServicePointManager.s_configurationLoaded)
			{
				return;
			}
			object obj = ServicePointManager.s_configurationLoadedLock;
			lock (obj)
			{
				if (!ServicePointManager.s_configurationLoaded)
				{
					ServicePointManager.LoadConfiguration();
					ServicePointManager.s_configurationLoaded = true;
				}
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000438F8 File Offset: 0x00041AF8
		private static T TryInitialize<T>(Func<T, T> loadConfiguration, T fallbackDefault)
		{
			T result;
			try
			{
				result = loadConfiguration(fallbackDefault);
			}
			catch (Exception exception)
			{
				if (NclUtilities.IsFatal(exception))
				{
					throw;
				}
				result = fallbackDefault;
			}
			return result;
		}

		// Token: 0x04001169 RID: 4457
		public const int DefaultNonPersistentConnectionLimit = 4;

		// Token: 0x0400116A RID: 4458
		public const int DefaultPersistentConnectionLimit = 2;

		// Token: 0x0400116B RID: 4459
		private const int DefaultAspPersistentConnectionLimit = 10;

		// Token: 0x0400116C RID: 4460
		internal static readonly string SpecialConnectGroupName = "/.NET/NetClasses/HttpWebRequest/CONNECT__Group$$/";

		// Token: 0x0400116D RID: 4461
		internal static readonly TimerThread.Callback s_IdleServicePointTimeoutDelegate = new TimerThread.Callback(ServicePointManager.IdleServicePointTimeoutCallback);

		// Token: 0x0400116E RID: 4462
		private static Hashtable s_ServicePointTable = new Hashtable(10);

		// Token: 0x0400116F RID: 4463
		private static volatile TimerThread.Queue s_ServicePointIdlingQueue = TimerThread.GetOrCreateQueue(100000);

		// Token: 0x04001170 RID: 4464
		private static int s_MaxServicePoints = 0;

		// Token: 0x04001171 RID: 4465
		private static volatile CertPolicyValidationCallback s_CertPolicyValidationCallback = new CertPolicyValidationCallback();

		// Token: 0x04001172 RID: 4466
		private static volatile ServerCertValidationCallback s_ServerCertValidationCallback = null;

		// Token: 0x04001173 RID: 4467
		private static SecurityProtocolType s_SecurityProtocolType;

		// Token: 0x04001174 RID: 4468
		private static bool s_reusePort;

		// Token: 0x04001175 RID: 4469
		private static bool? s_reusePortSupported = null;

		// Token: 0x04001176 RID: 4470
		private static bool s_disableStrongCrypto;

		// Token: 0x04001177 RID: 4471
		private static bool s_disableSendAuxRecord;

		// Token: 0x04001178 RID: 4472
		private static bool s_disableSystemDefaultTlsVersions;

		// Token: 0x04001179 RID: 4473
		private static SslProtocols s_defaultSslProtocols;

		// Token: 0x0400117A RID: 4474
		private static bool s_disableCertificateEKUs;

		// Token: 0x0400117B RID: 4475
		private static bool s_useHttpPipeliningAndBufferPooling;

		// Token: 0x0400117C RID: 4476
		private static bool s_useSafeSynchronousClose;

		// Token: 0x0400117D RID: 4477
		private static bool s_useStrictRfcInterimResponseHandling;

		// Token: 0x0400117E RID: 4478
		private static bool s_allowDangerousUnicodeDecompositions;

		// Token: 0x0400117F RID: 4479
		private static bool s_useStrictIPv6AddressParsing;

		// Token: 0x04001180 RID: 4480
		private static bool s_allowAllUriEncodingExpansion;

		// Token: 0x04001181 RID: 4481
		private static volatile Hashtable s_ConfigTable = null;

		// Token: 0x04001182 RID: 4482
		private static volatile int s_ConnectionLimit = ServicePointManager.PersistentConnectionLimit;

		// Token: 0x04001183 RID: 4483
		internal static volatile bool s_UseTcpKeepAlive = false;

		// Token: 0x04001184 RID: 4484
		internal static volatile int s_TcpKeepAliveTime;

		// Token: 0x04001185 RID: 4485
		internal static volatile int s_TcpKeepAliveInterval;

		// Token: 0x04001186 RID: 4486
		private static volatile bool s_UserChangedLimit;

		// Token: 0x04001187 RID: 4487
		private static object s_configurationLoadedLock = new object();

		// Token: 0x04001188 RID: 4488
		private static volatile bool s_configurationLoaded = false;

		// Token: 0x04001189 RID: 4489
		private const string RegistryGlobalStrongCryptoName = "SchUseStrongCrypto";

		// Token: 0x0400118A RID: 4490
		private const string RegistryGlobalReusePortName = "HWRPortReuseOnSocketBind";

		// Token: 0x0400118B RID: 4491
		private const string RegistryGlobalSendAuxRecordName = "SchSendAuxRecord";

		// Token: 0x0400118C RID: 4492
		private const string RegistryLocalSendAuxRecordName = "System.Net.ServicePointManager.SchSendAuxRecord";

		// Token: 0x0400118D RID: 4493
		private const string RegistryGlobalSystemDefaultTlsVersionsName = "SystemDefaultTlsVersions";

		// Token: 0x0400118E RID: 4494
		private const string RegistryLocalSystemDefaultTlsVersionsName = "System.Net.ServicePointManager.SystemDefaultTlsVersions";

		// Token: 0x0400118F RID: 4495
		private const string RegistryLocalSecureProtocolName = "System.Net.ServicePointManager.SecurityProtocol";

		// Token: 0x04001190 RID: 4496
		private const string RegistryGlobalRequireCertificateEKUs = "RequireCertificateEKUs";

		// Token: 0x04001191 RID: 4497
		private const string RegistryLocalRequireCertificateEKUs = "System.Net.ServicePointManager.RequireCertificateEKUs";

		// Token: 0x04001192 RID: 4498
		private const string RegistryGlobalUseHttpPipeliningAndBufferPooling = "UseHttpPipeliningAndBufferPooling";

		// Token: 0x04001193 RID: 4499
		private const string RegistryLocalUseHttpPipeliningAndBufferPooling = "System.Net.ServicePointManager.UseHttpPipeliningAndBufferPooling";

		// Token: 0x04001194 RID: 4500
		private const string RegistryGlobalUseSafeSynchronousClose = "UseSafeSynchronousClose";

		// Token: 0x04001195 RID: 4501
		private const string RegistryLocalUseSafeSynchronousClose = "System.Net.ServicePointManager.UseSafeSynchronousClose";

		// Token: 0x04001196 RID: 4502
		private const string RegistryGlobalUseStrictRfcInterimResponseHandling = "UseStrictRfcInterimResponseHandling";

		// Token: 0x04001197 RID: 4503
		private const string RegistryLocalUseStrictRfcInterimResponseHandling = "System.Net.ServicePointManager.UseStrictRfcInterimResponseHandling";

		// Token: 0x04001198 RID: 4504
		private const string RegistryGlobalAllowDangerousUnicodeDecompositions = "AllowDangerousUnicodeDecompositions";

		// Token: 0x04001199 RID: 4505
		private const string RegistryLocalAllowDangerousUnicodeDecompositions = "System.Uri.AllowDangerousUnicodeDecompositions";

		// Token: 0x0400119A RID: 4506
		private const string RegistryGlobalUseStrictIPv6AddressParsing = "UseStrictIPv6AddressParsing";

		// Token: 0x0400119B RID: 4507
		private const string RegistryLocalUseStrictIPv6AddressParsing = "System.Uri.UseStrictIPv6AddressParsing";

		// Token: 0x0400119C RID: 4508
		private const string RegistryGlobalAllowAllUriEncodingExpansion = "AllowAllUriEncodingExpansion";

		// Token: 0x0400119D RID: 4509
		private const string RegistryLocalAllowAllUriEncodingExpansion = "System.Uri.AllowAllUriEncodingExpansion";
	}
}
