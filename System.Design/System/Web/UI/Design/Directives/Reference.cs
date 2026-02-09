using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000189 RID: 393
	internal class Reference
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0005450E File Offset: 0x0005270E
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x00054516 File Offset: 0x00052716
		[Filterable(false)]
		[UrlProperty("*.aspx")]
		public string Page { get; set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x0005451F File Offset: 0x0005271F
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00054527 File Offset: 0x00052727
		[Filterable(false)]
		[UrlProperty("*.ascx")]
		public string Control { get; set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00054530 File Offset: 0x00052730
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00054538 File Offset: 0x00052738
		[Filterable(false)]
		[UrlProperty("*.aspx;*.ascx")]
		public string VirtualPath { get; set; }
	}
}
