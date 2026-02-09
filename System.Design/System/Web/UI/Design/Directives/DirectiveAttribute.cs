using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200016F RID: 367
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
	public sealed class DirectiveAttribute : Attribute
	{
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x000534CE File Offset: 0x000516CE
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x000534D6 File Offset: 0x000516D6
		public bool Culture { get; set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x000534DF File Offset: 0x000516DF
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x000534E7 File Offset: 0x000516E7
		public string BuilderType { get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x000534F0 File Offset: 0x000516F0
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x000534F8 File Offset: 0x000516F8
		public bool AllowedOnMobilePages { get; set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x00053501 File Offset: 0x00051701
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x00053509 File Offset: 0x00051709
		public string RenameType { get; set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00053512 File Offset: 0x00051712
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x0005351A File Offset: 0x0005171A
		public bool ServerLanguageExtensions { get; set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00053523 File Offset: 0x00051723
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x0005352B File Offset: 0x0005172B
		public bool ServerLanguageNames { get; set; }

		// Token: 0x06000D1D RID: 3357 RVA: 0x00053534 File Offset: 0x00051734
		public DirectiveAttribute()
		{
			this.AllowedOnMobilePages = true;
		}
	}
}
