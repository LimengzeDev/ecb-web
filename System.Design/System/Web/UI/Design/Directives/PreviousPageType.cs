using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000188 RID: 392
	internal class PreviousPageType
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x000544EC File Offset: 0x000526EC
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x000544F4 File Offset: 0x000526F4
		[Filterable(false)]
		public string TypeName { get; set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x000544FD File Offset: 0x000526FD
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00054505 File Offset: 0x00052705
		[Filterable(false)]
		[UrlProperty("*.aspx")]
		public string VirtualPath { get; set; }
	}
}
