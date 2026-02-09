using System;
using System.Configuration;
using System.Net.Cache;
using System.Threading;
using Microsoft.Win32;

namespace System.Net.Configuration
{
	// Token: 0x0200033E RID: 830
	internal sealed class RequestCachingSectionInternal
	{
		// Token: 0x06001D96 RID: 7574 RVA: 0x0008BFEC File Offset: 0x0008A1EC
		private RequestCachingSectionInternal()
		{
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0008BFF4 File Offset: 0x0008A1F4
		internal RequestCachingSectionInternal(RequestCachingSection section)
		{
			if (!section.DisableAllCaching)
			{
				this.defaultCachePolicy = new RequestCachePolicy(section.DefaultPolicyLevel);
				this.isPrivateCache = section.IsPrivateCache;
				this.unspecifiedMaximumAge = section.UnspecifiedMaximumAge;
			}
			else
			{
				this.disableAllCaching = true;
			}
			this.httpRequestCacheValidator = new HttpRequestCacheValidator(false, this.UnspecifiedMaximumAge);
			this.ftpRequestCacheValidator = new FtpRequestCacheValidator(false, this.UnspecifiedMaximumAge);
			this.defaultCache = new WinInetCache(this.IsPrivateCache, true, true);
			if (section.DisableAllCaching)
			{
				return;
			}
			HttpCachePolicyElement httpCachePolicyElement = section.DefaultHttpCachePolicy;
			if (httpCachePolicyElement.WasReadFromConfig)
			{
				if (httpCachePolicyElement.PolicyLevel == HttpRequestCacheLevel.Default)
				{
					HttpCacheAgeControl cacheAgeControl = (httpCachePolicyElement.MinimumFresh != TimeSpan.MinValue) ? HttpCacheAgeControl.MaxAgeAndMinFresh : HttpCacheAgeControl.MaxAgeAndMaxStale;
					this.defaultHttpCachePolicy = new HttpRequestCachePolicy(cacheAgeControl, httpCachePolicyElement.MaximumAge, (httpCachePolicyElement.MinimumFresh != TimeSpan.MinValue) ? httpCachePolicyElement.MinimumFresh : httpCachePolicyElement.MaximumStale);
				}
				else
				{
					this.defaultHttpCachePolicy = new HttpRequestCachePolicy(httpCachePolicyElement.PolicyLevel);
				}
			}
			FtpCachePolicyElement ftpCachePolicyElement = section.DefaultFtpCachePolicy;
			if (ftpCachePolicyElement.WasReadFromConfig)
			{
				this.defaultFtpCachePolicy = new RequestCachePolicy(ftpCachePolicyElement.PolicyLevel);
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x0008C114 File Offset: 0x0008A314
		internal static object ClassSyncObject
		{
			get
			{
				if (RequestCachingSectionInternal.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref RequestCachingSectionInternal.classSyncObject, value, null);
				}
				return RequestCachingSectionInternal.classSyncObject;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x0008C140 File Offset: 0x0008A340
		internal bool DisableAllCaching
		{
			get
			{
				return this.disableAllCaching;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x0008C148 File Offset: 0x0008A348
		internal RequestCache DefaultCache
		{
			get
			{
				return this.defaultCache;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x0008C150 File Offset: 0x0008A350
		internal RequestCachePolicy DefaultCachePolicy
		{
			get
			{
				return this.defaultCachePolicy;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x0008C158 File Offset: 0x0008A358
		internal bool IsPrivateCache
		{
			get
			{
				return this.isPrivateCache;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x0008C160 File Offset: 0x0008A360
		internal TimeSpan UnspecifiedMaximumAge
		{
			get
			{
				return this.unspecifiedMaximumAge;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x0008C168 File Offset: 0x0008A368
		internal HttpRequestCachePolicy DefaultHttpCachePolicy
		{
			get
			{
				return this.defaultHttpCachePolicy;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x0008C170 File Offset: 0x0008A370
		internal RequestCachePolicy DefaultFtpCachePolicy
		{
			get
			{
				return this.defaultFtpCachePolicy;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x0008C178 File Offset: 0x0008A378
		internal HttpRequestCacheValidator DefaultHttpValidator
		{
			get
			{
				return this.httpRequestCacheValidator;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x0008C180 File Offset: 0x0008A380
		internal FtpRequestCacheValidator DefaultFtpValidator
		{
			get
			{
				return this.ftpRequestCacheValidator;
			}
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x0008C188 File Offset: 0x0008A388
		internal static RequestCachingSectionInternal GetSection()
		{
			object obj = RequestCachingSectionInternal.ClassSyncObject;
			RequestCachingSectionInternal result;
			lock (obj)
			{
				RequestCachingSection requestCachingSection = PrivilegedConfigurationManager.GetSection(ConfigurationStrings.RequestCachingSectionPath) as RequestCachingSection;
				if (requestCachingSection == null)
				{
					result = null;
				}
				else
				{
					try
					{
						result = new RequestCachingSectionInternal(requestCachingSection);
					}
					catch (Exception ex)
					{
						if (NclUtilities.IsFatal(ex))
						{
							throw;
						}
						throw new ConfigurationErrorsException(SR.GetString("net_config_requestcaching"), ex);
					}
				}
			}
			return result;
		}

		// Token: 0x04001C42 RID: 7234
		private static object classSyncObject;

		// Token: 0x04001C43 RID: 7235
		private RequestCache defaultCache;

		// Token: 0x04001C44 RID: 7236
		private HttpRequestCachePolicy defaultHttpCachePolicy;

		// Token: 0x04001C45 RID: 7237
		private RequestCachePolicy defaultFtpCachePolicy;

		// Token: 0x04001C46 RID: 7238
		private RequestCachePolicy defaultCachePolicy;

		// Token: 0x04001C47 RID: 7239
		private bool disableAllCaching;

		// Token: 0x04001C48 RID: 7240
		private HttpRequestCacheValidator httpRequestCacheValidator;

		// Token: 0x04001C49 RID: 7241
		private FtpRequestCacheValidator ftpRequestCacheValidator;

		// Token: 0x04001C4A RID: 7242
		private bool isPrivateCache;

		// Token: 0x04001C4B RID: 7243
		private TimeSpan unspecifiedMaximumAge;
	}
}
