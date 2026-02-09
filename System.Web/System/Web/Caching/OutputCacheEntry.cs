using System;
using System.Collections.Generic;

namespace System.Web.Caching
{
	// Token: 0x02000887 RID: 2183
	[Serializable]
	internal class OutputCacheEntry : IOutputCacheEntry
	{
		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x060066C8 RID: 26312 RVA: 0x0016A4D4 File Offset: 0x001686D4
		internal Guid CachedVaryId
		{
			get
			{
				return this._cachedVaryId;
			}
		}

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x060066C9 RID: 26313 RVA: 0x0016A4DC File Offset: 0x001686DC
		internal HttpCachePolicySettings Settings
		{
			get
			{
				return this._settings;
			}
		}

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x060066CA RID: 26314 RVA: 0x0016A4E4 File Offset: 0x001686E4
		internal string KernelCacheUrl
		{
			get
			{
				return this._kernelCacheUrl;
			}
		}

		// Token: 0x17001CC1 RID: 7361
		// (get) Token: 0x060066CB RID: 26315 RVA: 0x0016A4EC File Offset: 0x001686EC
		internal string DependenciesKey
		{
			get
			{
				return this._dependenciesKey;
			}
		}

		// Token: 0x17001CC2 RID: 7362
		// (get) Token: 0x060066CC RID: 26316 RVA: 0x0016A4F4 File Offset: 0x001686F4
		internal string[] Dependencies
		{
			get
			{
				return this._dependencies;
			}
		}

		// Token: 0x17001CC3 RID: 7363
		// (get) Token: 0x060066CD RID: 26317 RVA: 0x0016A4FC File Offset: 0x001686FC
		internal int StatusCode
		{
			get
			{
				return this._statusCode;
			}
		}

		// Token: 0x17001CC4 RID: 7364
		// (get) Token: 0x060066CE RID: 26318 RVA: 0x0016A504 File Offset: 0x00168704
		internal string StatusDescription
		{
			get
			{
				return this._statusDescription;
			}
		}

		// Token: 0x17001CC5 RID: 7365
		// (get) Token: 0x060066CF RID: 26319 RVA: 0x0016A50C File Offset: 0x0016870C
		// (set) Token: 0x060066D0 RID: 26320 RVA: 0x0016A514 File Offset: 0x00168714
		public List<HeaderElement> HeaderElements
		{
			get
			{
				return this._headerElements;
			}
			set
			{
				this._headerElements = value;
			}
		}

		// Token: 0x17001CC6 RID: 7366
		// (get) Token: 0x060066D1 RID: 26321 RVA: 0x0016A51D File Offset: 0x0016871D
		// (set) Token: 0x060066D2 RID: 26322 RVA: 0x0016A525 File Offset: 0x00168725
		public List<ResponseElement> ResponseElements
		{
			get
			{
				return this._responseElements;
			}
			set
			{
				this._responseElements = value;
			}
		}

		// Token: 0x060066D3 RID: 26323 RVA: 0x000031C1 File Offset: 0x000013C1
		private OutputCacheEntry()
		{
		}

		// Token: 0x060066D4 RID: 26324 RVA: 0x0016A530 File Offset: 0x00168730
		internal OutputCacheEntry(Guid cachedVaryId, HttpCachePolicySettings settings, string kernelCacheUrl, string dependenciesKey, string[] dependencies, int statusCode, string statusDescription, List<HeaderElement> headerElements, List<ResponseElement> responseElements)
		{
			this._cachedVaryId = cachedVaryId;
			this._settings = settings;
			this._kernelCacheUrl = kernelCacheUrl;
			this._dependenciesKey = dependenciesKey;
			this._dependencies = dependencies;
			this._statusCode = statusCode;
			this._statusDescription = statusDescription;
			this._headerElements = headerElements;
			this._responseElements = responseElements;
		}

		// Token: 0x040034F8 RID: 13560
		private Guid _cachedVaryId;

		// Token: 0x040034F9 RID: 13561
		private HttpCachePolicySettings _settings;

		// Token: 0x040034FA RID: 13562
		private string _kernelCacheUrl;

		// Token: 0x040034FB RID: 13563
		private string _dependenciesKey;

		// Token: 0x040034FC RID: 13564
		private string[] _dependencies;

		// Token: 0x040034FD RID: 13565
		private int _statusCode;

		// Token: 0x040034FE RID: 13566
		private string _statusDescription;

		// Token: 0x040034FF RID: 13567
		private List<HeaderElement> _headerElements;

		// Token: 0x04003500 RID: 13568
		private List<ResponseElement> _responseElements;
	}
}
