using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000184 RID: 388
	[SchemaElementName("OutputCache")]
	internal class OutputCacheAsix
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0005410A File Offset: 0x0005230A
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x00054112 File Offset: 0x00052312
		[Filterable(false)]
		public bool DiskCacheable { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0005411B File Offset: 0x0005231B
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00054123 File Offset: 0x00052323
		[Filterable(false)]
		public int Duration { get; set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0005412C File Offset: 0x0005232C
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00054134 File Offset: 0x00052334
		[Filterable(false)]
		public OutputCacheLocation Location { get; set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0005413D File Offset: 0x0005233D
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00054145 File Offset: 0x00052345
		[Filterable(false)]
		public string SqlDependency { get; set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0005414E File Offset: 0x0005234E
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x00054156 File Offset: 0x00052356
		[Filterable(false)]
		public string VaryByContentEncoding { get; set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0005415F File Offset: 0x0005235F
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00054167 File Offset: 0x00052367
		[Filterable(false)]
		public string VaryByCustom { get; set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00054170 File Offset: 0x00052370
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00054178 File Offset: 0x00052378
		[Filterable(false)]
		public string VaryByHeader { get; set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00054181 File Offset: 0x00052381
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00054189 File Offset: 0x00052389
		[Filterable(false)]
		public string VaryByParam { get; set; }
	}
}
