using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200017D RID: 381
	internal class Master
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00053E16 File Offset: 0x00052016
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x00053E1E File Offset: 0x0005201E
		[Filterable(false)]
		public bool AutoEventWireup { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00053E27 File Offset: 0x00052027
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x00053E2F File Offset: 0x0005202F
		[Filterable(false)]
		public string ClassName { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00053E38 File Offset: 0x00052038
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x00053E40 File Offset: 0x00052040
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeBehind { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x00053E49 File Offset: 0x00052049
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x00053E51 File Offset: 0x00052051
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeFile { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x00053E5A File Offset: 0x0005205A
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x00053E62 File Offset: 0x00052062
		[Filterable(false)]
		public string CodeFileBaseClass { get; set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00053E6B File Offset: 0x0005206B
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x00053E73 File Offset: 0x00052073
		[Filterable(false)]
		public CompilationMode CompilationMode { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x00053E7C File Offset: 0x0005207C
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x00053E84 File Offset: 0x00052084
		[Filterable(false)]
		public string CompilerOptions { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x00053E8D File Offset: 0x0005208D
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x00053E95 File Offset: 0x00052095
		[Filterable(false)]
		public bool Debug { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00053E9E File Offset: 0x0005209E
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x00053EA6 File Offset: 0x000520A6
		[Directive(AllowedOnMobilePages = false)]
		public bool EnableTheming { get; set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00053EAF File Offset: 0x000520AF
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x00053EB7 File Offset: 0x000520B7
		public bool EnableViewState { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00053EC0 File Offset: 0x000520C0
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x00053EC8 File Offset: 0x000520C8
		[Filterable(false)]
		public bool Explicit { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00053ED1 File Offset: 0x000520D1
		// (set) Token: 0x06000D9C RID: 3484 RVA: 0x00053ED9 File Offset: 0x000520D9
		[Filterable(false)]
		[Directive(RenameType = "class")]
		public string Inherits { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00053EE2 File Offset: 0x000520E2
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x00053EEA File Offset: 0x000520EA
		[Filterable(false)]
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00053EF3 File Offset: 0x000520F3
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x00053EFB File Offset: 0x000520FB
		[Filterable(false)]
		public bool LinePragmas { get; set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x00053F04 File Offset: 0x00052104
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x00053F0C File Offset: 0x0005210C
		[Directive(AllowedOnMobilePages = false, BuilderType = "master")]
		[UrlProperty("*.master")]
		public string MasterPageFile { get; set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x00053F15 File Offset: 0x00052115
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x00053F1D File Offset: 0x0005211D
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string Src { get; set; }

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x00053F26 File Offset: 0x00052126
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x00053F2E File Offset: 0x0005212E
		[Filterable(false)]
		public bool Strict { get; set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x00053F37 File Offset: 0x00052137
		// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x00053F3F File Offset: 0x0005213F
		[Browsable(false)]
		[Filterable(false)]
		public string TargetSchema { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00053F48 File Offset: 0x00052148
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x00053F50 File Offset: 0x00052150
		[Filterable(false)]
		[TypeConverter(typeof(WarningLevelConverter))]
		public WarningLevel WarningLevel { get; set; }
	}
}
