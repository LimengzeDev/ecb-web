using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200018A RID: 394
	internal class Register
	{
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00054541 File Offset: 0x00052741
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00054549 File Offset: 0x00052749
		[Filterable(false)]
		public string Assembly { get; set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00054552 File Offset: 0x00052752
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x0005455A File Offset: 0x0005275A
		[Filterable(false)]
		public string Namespace { get; set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00054563 File Offset: 0x00052763
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x0005456B File Offset: 0x0005276B
		[Filterable(false)]
		[UrlProperty("*.ascx")]
		public string Src { get; set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00054574 File Offset: 0x00052774
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x0005457C File Offset: 0x0005277C
		[Filterable(false)]
		public string TagName { get; set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00054585 File Offset: 0x00052785
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x0005458D File Offset: 0x0005278D
		[Filterable(false)]
		public string TagPrefix { get; set; }
	}
}
