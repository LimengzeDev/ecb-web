using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000182 RID: 386
	internal class OutputCache
	{
		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00053FE9 File Offset: 0x000521E9
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x00053FF1 File Offset: 0x000521F1
		public string CacheProfile { get; set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00053FFA File Offset: 0x000521FA
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00054002 File Offset: 0x00052202
		[Filterable(false)]
		public int Duration { get; set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0005400B File Offset: 0x0005220B
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00054013 File Offset: 0x00052213
		[Filterable(false)]
		public OutputCacheLocation Location { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0005401C File Offset: 0x0005221C
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x00054024 File Offset: 0x00052224
		[Filterable(false)]
		public bool NoStore { get; set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0005402D File Offset: 0x0005222D
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00054035 File Offset: 0x00052235
		[Filterable(false)]
		public string SqlDependency { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0005403E File Offset: 0x0005223E
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00054046 File Offset: 0x00052246
		[Filterable(false)]
		public string VaryByControl { get; set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0005404F File Offset: 0x0005224F
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00054057 File Offset: 0x00052257
		[Filterable(false)]
		public string VaryByContentEncoding { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00054060 File Offset: 0x00052260
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x00054068 File Offset: 0x00052268
		[Filterable(false)]
		public string VaryByCustom { get; set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00054071 File Offset: 0x00052271
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x00054079 File Offset: 0x00052279
		[Filterable(false)]
		public string VaryByHeader { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00054082 File Offset: 0x00052282
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x0005408A File Offset: 0x0005228A
		[Filterable(false)]
		public string VaryByParam { get; set; }
	}
}
