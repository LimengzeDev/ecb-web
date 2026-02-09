using System;
using System.Globalization;
using System.Net.Cache;
using System.Net.Security;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;

namespace System.Net.Http
{
	// Token: 0x02000002 RID: 2
	public class WebRequestHandler : HttpClientHandler
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		public AuthenticationLevel AuthenticationLevel
		{
			get
			{
				return this.authenticationLevel;
			}
			set
			{
				base.CheckDisposedOrStarted();
				this.authenticationLevel = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020E7 File Offset: 0x000002E7
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000020EF File Offset: 0x000002EF
		public TokenImpersonationLevel ImpersonationLevel
		{
			get
			{
				return this.impersonationLevel;
			}
			set
			{
				base.CheckDisposedOrStarted();
				this.impersonationLevel = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020FE File Offset: 0x000002FE
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002106 File Offset: 0x00000306
		public bool AllowPipelining
		{
			get
			{
				return this.allowPipelining;
			}
			set
			{
				base.CheckDisposedOrStarted();
				this.allowPipelining = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002115 File Offset: 0x00000315
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000211D File Offset: 0x0000031D
		public bool UnsafeAuthenticatedConnectionSharing
		{
			get
			{
				return this.unsafeAuthenticatedConnectionSharing;
			}
			[SecuritySafeCritical]
			set
			{
				base.CheckDisposedOrStarted();
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				this.unsafeAuthenticatedConnectionSharing = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002136 File Offset: 0x00000336
		// (set) Token: 0x0600000A RID: 10 RVA: 0x0000213E File Offset: 0x0000033E
		public int MaxResponseHeadersLength
		{
			get
			{
				return this.maxResponseHeadersLength;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.CheckDisposedOrStarted();
				this.maxResponseHeadersLength = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000215C File Offset: 0x0000035C
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002164 File Offset: 0x00000364
		public int ReadWriteTimeout
		{
			get
			{
				return this.readWriteTimeout;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				base.CheckDisposedOrStarted();
				this.readWriteTimeout = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002182 File Offset: 0x00000382
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000218A File Offset: 0x0000038A
		public RequestCachePolicy CachePolicy
		{
			get
			{
				return this.cachePolicy;
			}
			set
			{
				base.CheckDisposedOrStarted();
				this.cachePolicy = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002199 File Offset: 0x00000399
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021A0 File Offset: 0x000003A0
		public TimeSpan ContinueTimeout
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000021A8 File Offset: 0x000003A8
		public X509CertificateCollection ClientCertificates
		{
			get
			{
				if (base.ClientCertificateOptions != ClientCertificateOption.Manual)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, WrSR.net_http_invalid_enable_first, new object[]
					{
						"ClientCertificateOptions",
						"Manual"
					}));
				}
				if (this.clientCertificates == null)
				{
					this.clientCertificates = new X509CertificateCollection();
				}
				return this.clientCertificates;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002203 File Offset: 0x00000403
		// (set) Token: 0x06000013 RID: 19 RVA: 0x0000220A File Offset: 0x0000040A
		public RemoteCertificateValidationCallback ServerCertificateValidationCallback
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002214 File Offset: 0x00000414
		public WebRequestHandler()
		{
			this.allowPipelining = true;
			this.authenticationLevel = AuthenticationLevel.MutualAuthRequested;
			this.cachePolicy = WebRequest.DefaultCachePolicy;
			this.impersonationLevel = TokenImpersonationLevel.Delegation;
			this.maxResponseHeadersLength = HttpWebRequest.DefaultMaximumResponseHeadersLength;
			this.readWriteTimeout = 300000;
			this.unsafeAuthenticatedConnectionSharing = false;
			this.clientCertificates = null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000226C File Offset: 0x0000046C
		internal override void InitializeWebRequest(HttpRequestMessage request, HttpWebRequest webRequest)
		{
			webRequest.AuthenticationLevel = this.authenticationLevel;
			webRequest.CachePolicy = this.cachePolicy;
			webRequest.ImpersonationLevel = this.impersonationLevel;
			webRequest.MaximumResponseHeadersLength = this.maxResponseHeadersLength;
			webRequest.Pipelined = this.allowPipelining;
			webRequest.ReadWriteTimeout = this.readWriteTimeout;
			webRequest.UnsafeAuthenticatedConnectionSharing = this.unsafeAuthenticatedConnectionSharing;
			if (base.ClientCertificateOptions == ClientCertificateOption.Manual && this.clientCertificates != null && this.clientCertificates.Count > 0)
			{
				webRequest.ClientCertificates = this.clientCertificates;
			}
		}

		// Token: 0x04000001 RID: 1
		private AuthenticationLevel authenticationLevel;

		// Token: 0x04000002 RID: 2
		private TokenImpersonationLevel impersonationLevel;

		// Token: 0x04000003 RID: 3
		private bool allowPipelining;

		// Token: 0x04000004 RID: 4
		private bool unsafeAuthenticatedConnectionSharing;

		// Token: 0x04000005 RID: 5
		private int maxResponseHeadersLength;

		// Token: 0x04000006 RID: 6
		private int readWriteTimeout;

		// Token: 0x04000007 RID: 7
		private RequestCachePolicy cachePolicy;

		// Token: 0x04000008 RID: 8
		private X509CertificateCollection clientCertificates;
	}
}
