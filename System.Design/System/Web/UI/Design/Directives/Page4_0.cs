using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000187 RID: 391
	[SchemaElementName("Page")]
	internal class Page4_0 : Page
	{
		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000544A8 File Offset: 0x000526A8
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x000544B0 File Offset: 0x000526B0
		[Browsable(false)]
		[Filterable(false)]
		public string Description { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x000544B9 File Offset: 0x000526B9
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x000544C1 File Offset: 0x000526C1
		public string MetaDescription { get; set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000544CA File Offset: 0x000526CA
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x000544D2 File Offset: 0x000526D2
		public string MetaKeywords { get; set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x000544DB File Offset: 0x000526DB
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x000544E3 File Offset: 0x000526E3
		public ViewStateMode ViewStateMode { get; set; }
	}
}
