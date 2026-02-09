using System;

namespace System.Web.Http.Filters
{
	// Token: 0x02000063 RID: 99
	public sealed class FilterInfo
	{
		// Token: 0x06000231 RID: 561 RVA: 0x000098D7 File Offset: 0x00007AD7
		public FilterInfo(IFilter instance, FilterScope scope)
		{
			if (instance == null)
			{
				throw Error.ArgumentNull("instance");
			}
			this.Instance = instance;
			this.Scope = scope;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000098FB File Offset: 0x00007AFB
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00009903 File Offset: 0x00007B03
		public IFilter Instance { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000990C File Offset: 0x00007B0C
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00009914 File Offset: 0x00007B14
		public FilterScope Scope { get; private set; }
	}
}
