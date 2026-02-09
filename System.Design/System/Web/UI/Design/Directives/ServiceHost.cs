using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200018B RID: 395
	internal class ServiceHost
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00054596 File Offset: 0x00052796
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x0005459E File Offset: 0x0005279E
		public string CodeBehind { get; set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000545A7 File Offset: 0x000527A7
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000545AF File Offset: 0x000527AF
		public bool Debug { get; set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000545B8 File Offset: 0x000527B8
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x000545C0 File Offset: 0x000527C0
		public string Factory { get; set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x000545C9 File Offset: 0x000527C9
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x000545D1 File Offset: 0x000527D1
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000545DA File Offset: 0x000527DA
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000545E2 File Offset: 0x000527E2
		public string Service { get; set; }
	}
}
