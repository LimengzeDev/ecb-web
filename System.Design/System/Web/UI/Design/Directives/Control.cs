using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000176 RID: 374
	internal class Control
	{
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00053BD5 File Offset: 0x00051DD5
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x00053BDD File Offset: 0x00051DDD
		[Filterable(false)]
		public bool AutoEventWireup { get; set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00053BE6 File Offset: 0x00051DE6
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00053BEE File Offset: 0x00051DEE
		[Filterable(false)]
		public string ClassName { get; set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00053BF7 File Offset: 0x00051DF7
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x00053BFF File Offset: 0x00051DFF
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeBehind { get; set; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00053C08 File Offset: 0x00051E08
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00053C10 File Offset: 0x00051E10
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeFile { get; set; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x00053C19 File Offset: 0x00051E19
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x00053C21 File Offset: 0x00051E21
		[Filterable(false)]
		public string CodeFileBaseClass { get; set; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00053C2A File Offset: 0x00051E2A
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00053C32 File Offset: 0x00051E32
		[Filterable(false)]
		public CompilationMode CompilationMode { get; set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00053C3B File Offset: 0x00051E3B
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00053C43 File Offset: 0x00051E43
		[Filterable(false)]
		public string CompilerOptions { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00053C4C File Offset: 0x00051E4C
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00053C54 File Offset: 0x00051E54
		[Filterable(false)]
		public bool Debug { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00053C5D File Offset: 0x00051E5D
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00053C65 File Offset: 0x00051E65
		[Directive(AllowedOnMobilePages = false)]
		public bool EnableTheming { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x00053C6E File Offset: 0x00051E6E
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x00053C76 File Offset: 0x00051E76
		public bool EnableViewState { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00053C7F File Offset: 0x00051E7F
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x00053C87 File Offset: 0x00051E87
		[Filterable(false)]
		public bool Explicit { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00053C90 File Offset: 0x00051E90
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00053C98 File Offset: 0x00051E98
		[Filterable(false)]
		[Directive(RenameType = "class")]
		public string Inherits { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00053CA1 File Offset: 0x00051EA1
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x00053CA9 File Offset: 0x00051EA9
		[Filterable(false)]
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00053CB2 File Offset: 0x00051EB2
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x00053CBA File Offset: 0x00051EBA
		[Filterable(false)]
		public bool LinePragmas { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00053CC3 File Offset: 0x00051EC3
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00053CCB File Offset: 0x00051ECB
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string Src { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x00053CD4 File Offset: 0x00051ED4
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x00053CDC File Offset: 0x00051EDC
		[Filterable(false)]
		public bool Strict { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00053CE5 File Offset: 0x00051EE5
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x00053CED File Offset: 0x00051EED
		[Browsable(false)]
		[Filterable(false)]
		public string TargetSchema { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00053CF6 File Offset: 0x00051EF6
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x00053CFE File Offset: 0x00051EFE
		[Filterable(false)]
		[TypeConverter(typeof(WarningLevelConverter))]
		public WarningLevel WarningLevel { get; set; }
	}
}
