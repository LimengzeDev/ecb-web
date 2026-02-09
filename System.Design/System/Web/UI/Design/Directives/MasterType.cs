using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000180 RID: 384
	[Directive(AllowedOnMobilePages = false)]
	internal class MasterType
	{
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00053FA5 File Offset: 0x000521A5
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00053FAD File Offset: 0x000521AD
		[Filterable(false)]
		public string TypeName { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00053FB6 File Offset: 0x000521B6
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00053FBE File Offset: 0x000521BE
		[Filterable(false)]
		[UrlProperty("*.master")]
		public string VirtualPath { get; set; }
	}
}
