using System;

namespace System.Web.Routing
{
	// Token: 0x0200013D RID: 317
	internal class BoundUrl
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060012F6 RID: 4854 RVA: 0x00036925 File Offset: 0x00034B25
		// (set) Token: 0x060012F7 RID: 4855 RVA: 0x0003692D File Offset: 0x00034B2D
		public string Url { get; set; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x00036936 File Offset: 0x00034B36
		// (set) Token: 0x060012F9 RID: 4857 RVA: 0x0003693E File Offset: 0x00034B3E
		public RouteValueDictionary Values { get; set; }
	}
}
