using System;
using System.Globalization;

namespace System.Net.Cache
{
	// Token: 0x02000315 RID: 789
	public class HttpRequestCachePolicy : RequestCachePolicy
	{
		// Token: 0x06001C08 RID: 7176 RVA: 0x0008589D File Offset: 0x00083A9D
		public HttpRequestCachePolicy() : this(HttpRequestCacheLevel.Default)
		{
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x000858A8 File Offset: 0x00083AA8
		public HttpRequestCachePolicy(HttpRequestCacheLevel level) : base(HttpRequestCachePolicy.MapLevel(level))
		{
			this.m_Level = level;
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x000858F4 File Offset: 0x00083AF4
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan ageOrFreshOrStale) : this(HttpRequestCacheLevel.Default)
		{
			switch (cacheAgeControl)
			{
			case HttpCacheAgeControl.MinFresh:
				this.m_MinFresh = ageOrFreshOrStale;
				return;
			case HttpCacheAgeControl.MaxAge:
				this.m_MaxAge = ageOrFreshOrStale;
				return;
			case HttpCacheAgeControl.MaxStale:
				this.m_MaxStale = ageOrFreshOrStale;
				return;
			}
			throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
			{
				"HttpCacheAgeControl"
			}), "cacheAgeControl");
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0008595C File Offset: 0x00083B5C
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan maxAge, TimeSpan freshOrStale) : this(HttpRequestCacheLevel.Default)
		{
			switch (cacheAgeControl)
			{
			case HttpCacheAgeControl.MinFresh:
				this.m_MinFresh = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxAge:
				this.m_MaxAge = maxAge;
				return;
			case HttpCacheAgeControl.MaxAgeAndMinFresh:
				this.m_MaxAge = maxAge;
				this.m_MinFresh = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxStale:
				this.m_MaxStale = freshOrStale;
				return;
			case HttpCacheAgeControl.MaxAgeAndMaxStale:
				this.m_MaxAge = maxAge;
				this.m_MaxStale = freshOrStale;
				return;
			}
			throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
			{
				"HttpCacheAgeControl"
			}), "cacheAgeControl");
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x000859EA File Offset: 0x00083BEA
		public HttpRequestCachePolicy(DateTime cacheSyncDate) : this(HttpRequestCacheLevel.Default)
		{
			this.m_LastSyncDateUtc = cacheSyncDate.ToUniversalTime();
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x00085A00 File Offset: 0x00083C00
		public HttpRequestCachePolicy(HttpCacheAgeControl cacheAgeControl, TimeSpan maxAge, TimeSpan freshOrStale, DateTime cacheSyncDate) : this(cacheAgeControl, maxAge, freshOrStale)
		{
			this.m_LastSyncDateUtc = cacheSyncDate.ToUniversalTime();
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001C0E RID: 7182 RVA: 0x00085A18 File Offset: 0x00083C18
		public new HttpRequestCacheLevel Level
		{
			get
			{
				return this.m_Level;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001C0F RID: 7183 RVA: 0x00085A20 File Offset: 0x00083C20
		public DateTime CacheSyncDate
		{
			get
			{
				if (this.m_LastSyncDateUtc == DateTime.MinValue || this.m_LastSyncDateUtc == DateTime.MaxValue)
				{
					return this.m_LastSyncDateUtc;
				}
				return this.m_LastSyncDateUtc.ToLocalTime();
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001C10 RID: 7184 RVA: 0x00085A58 File Offset: 0x00083C58
		internal DateTime InternalCacheSyncDateUtc
		{
			get
			{
				return this.m_LastSyncDateUtc;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x00085A60 File Offset: 0x00083C60
		public TimeSpan MaxAge
		{
			get
			{
				return this.m_MaxAge;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001C12 RID: 7186 RVA: 0x00085A68 File Offset: 0x00083C68
		public TimeSpan MinFresh
		{
			get
			{
				return this.m_MinFresh;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x00085A70 File Offset: 0x00083C70
		public TimeSpan MaxStale
		{
			get
			{
				return this.m_MaxStale;
			}
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x00085A78 File Offset: 0x00083C78
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Level:",
				this.m_Level.ToString(),
				(this.m_MaxAge == TimeSpan.MaxValue) ? string.Empty : (" MaxAge:" + this.m_MaxAge.ToString()),
				(this.m_MinFresh == TimeSpan.MinValue) ? string.Empty : (" MinFresh:" + this.m_MinFresh.ToString()),
				(this.m_MaxStale == TimeSpan.MinValue) ? string.Empty : (" MaxStale:" + this.m_MaxStale.ToString()),
				(this.CacheSyncDate == DateTime.MinValue) ? string.Empty : (" CacheSyncDate:" + this.CacheSyncDate.ToString(CultureInfo.CurrentCulture))
			});
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x00085B8A File Offset: 0x00083D8A
		private static RequestCacheLevel MapLevel(HttpRequestCacheLevel level)
		{
			if (level <= HttpRequestCacheLevel.NoCacheNoStore)
			{
				return (RequestCacheLevel)level;
			}
			if (level == HttpRequestCacheLevel.CacheOrNextCacheOnly)
			{
				return RequestCacheLevel.CacheOnly;
			}
			if (level == HttpRequestCacheLevel.Refresh)
			{
				return RequestCacheLevel.Reload;
			}
			throw new ArgumentOutOfRangeException("level");
		}

		// Token: 0x04001B50 RID: 6992
		internal static readonly HttpRequestCachePolicy BypassCache = new HttpRequestCachePolicy(HttpRequestCacheLevel.BypassCache);

		// Token: 0x04001B51 RID: 6993
		private HttpRequestCacheLevel m_Level;

		// Token: 0x04001B52 RID: 6994
		private DateTime m_LastSyncDateUtc = DateTime.MinValue;

		// Token: 0x04001B53 RID: 6995
		private TimeSpan m_MaxAge = TimeSpan.MaxValue;

		// Token: 0x04001B54 RID: 6996
		private TimeSpan m_MinFresh = TimeSpan.MinValue;

		// Token: 0x04001B55 RID: 6997
		private TimeSpan m_MaxStale = TimeSpan.MinValue;
	}
}
