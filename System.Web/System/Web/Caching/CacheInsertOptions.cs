using System;

namespace System.Web.Caching
{
	// Token: 0x02000874 RID: 2164
	public class CacheInsertOptions
	{
		// Token: 0x17001C8C RID: 7308
		// (get) Token: 0x060065F9 RID: 26105 RVA: 0x001675BA File Offset: 0x001657BA
		// (set) Token: 0x060065FA RID: 26106 RVA: 0x001675C2 File Offset: 0x001657C2
		public CacheDependency Dependencies { get; set; }

		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x060065FB RID: 26107 RVA: 0x001675CB File Offset: 0x001657CB
		// (set) Token: 0x060065FC RID: 26108 RVA: 0x001675D3 File Offset: 0x001657D3
		public DateTime AbsoluteExpiration { get; set; } = Cache.NoAbsoluteExpiration;

		// Token: 0x17001C8E RID: 7310
		// (get) Token: 0x060065FD RID: 26109 RVA: 0x001675DC File Offset: 0x001657DC
		// (set) Token: 0x060065FE RID: 26110 RVA: 0x001675E4 File Offset: 0x001657E4
		public TimeSpan SlidingExpiration { get; set; } = Cache.NoSlidingExpiration;

		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x060065FF RID: 26111 RVA: 0x001675ED File Offset: 0x001657ED
		// (set) Token: 0x06006600 RID: 26112 RVA: 0x001675F5 File Offset: 0x001657F5
		public CacheItemPriority Priority { get; set; } = CacheItemPriority.Normal;

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x06006601 RID: 26113 RVA: 0x001675FE File Offset: 0x001657FE
		// (set) Token: 0x06006602 RID: 26114 RVA: 0x00167606 File Offset: 0x00165806
		public CacheItemRemovedCallback OnRemovedCallback { get; set; }
	}
}
