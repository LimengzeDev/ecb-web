using System;
using System.ComponentModel;
using System.Web.Configuration;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000185 RID: 389
	internal class Page
	{
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x00054192 File Offset: 0x00052392
		// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x0005419A File Offset: 0x0005239A
		[Filterable(false)]
		public bool AspCompat { get; set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x000541A3 File Offset: 0x000523A3
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x000541AB File Offset: 0x000523AB
		[Filterable(false)]
		public bool Async { get; set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x000541B4 File Offset: 0x000523B4
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x000541BC File Offset: 0x000523BC
		[Filterable(false)]
		public string AsyncTimeout { get; set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x000541C5 File Offset: 0x000523C5
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x000541CD File Offset: 0x000523CD
		[Filterable(false)]
		public bool AutoEventWireup { get; set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x000541D6 File Offset: 0x000523D6
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x000541DE File Offset: 0x000523DE
		public bool Buffer { get; set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x000541E7 File Offset: 0x000523E7
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x000541EF File Offset: 0x000523EF
		[Filterable(false)]
		public string ClassName { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x000541F8 File Offset: 0x000523F8
		// (set) Token: 0x06000E02 RID: 3586 RVA: 0x00054200 File Offset: 0x00052400
		[Browsable(false)]
		public string ClientTarget { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00054209 File Offset: 0x00052409
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x00054211 File Offset: 0x00052411
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeBehind { get; set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0005421A File Offset: 0x0005241A
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x00054222 File Offset: 0x00052422
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string CodeFile { get; set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0005422B File Offset: 0x0005242B
		// (set) Token: 0x06000E08 RID: 3592 RVA: 0x00054233 File Offset: 0x00052433
		[Filterable(false)]
		public string CodeFileBaseClass { get; set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x0005423C File Offset: 0x0005243C
		// (set) Token: 0x06000E0A RID: 3594 RVA: 0x00054244 File Offset: 0x00052444
		public string CodePage { get; set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0005424D File Offset: 0x0005244D
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x00054255 File Offset: 0x00052455
		[Filterable(false)]
		public CompilationMode CompilationMode { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0005425E File Offset: 0x0005245E
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x00054266 File Offset: 0x00052466
		[Filterable(false)]
		public string CompilerOptions { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0005426F File Offset: 0x0005246F
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x00054277 File Offset: 0x00052477
		public string ContentType { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00054280 File Offset: 0x00052480
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x00054288 File Offset: 0x00052488
		[Directive(Culture = true)]
		public string Culture { get; set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00054291 File Offset: 0x00052491
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x00054299 File Offset: 0x00052499
		[Filterable(false)]
		public bool Debug { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x000542A2 File Offset: 0x000524A2
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x000542AA File Offset: 0x000524AA
		[Filterable(false)]
		public bool EnableEventValidation { get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x000542B3 File Offset: 0x000524B3
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x000542BB File Offset: 0x000524BB
		[Filterable(false)]
		public PagesEnableSessionState EnableSessionState { get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x000542C4 File Offset: 0x000524C4
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x000542CC File Offset: 0x000524CC
		[Directive(AllowedOnMobilePages = false)]
		public bool EnableTheming { get; set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x000542D5 File Offset: 0x000524D5
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x000542DD File Offset: 0x000524DD
		public bool EnableViewState { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x000542E6 File Offset: 0x000524E6
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x000542EE File Offset: 0x000524EE
		public bool EnableViewStateMac { get; set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x000542F7 File Offset: 0x000524F7
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x000542FF File Offset: 0x000524FF
		[UrlProperty("*.asp;*.aspx;*.cshtml;*.vbhtml;*.asmx;*.asax;*.ashx;*.asix;*.ascx;*.htm;*.html;*.xml;*.xsd;*.config;*.asa;*.css;*.shtm;*.shtml;*.php;*.jsp")]
		public string ErrorPage { get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00054308 File Offset: 0x00052508
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x00054310 File Offset: 0x00052510
		[Filterable(false)]
		public bool Explicit { get; set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x00054319 File Offset: 0x00052519
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x00054321 File Offset: 0x00052521
		[Filterable(false)]
		[Directive(RenameType = "class")]
		public string Inherits { get; set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0005432A File Offset: 0x0005252A
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x00054332 File Offset: 0x00052532
		[Filterable(false)]
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0005433B File Offset: 0x0005253B
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00054343 File Offset: 0x00052543
		public string LCID { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x0005434C File Offset: 0x0005254C
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00054354 File Offset: 0x00052554
		[Filterable(false)]
		public bool LinePragmas { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x0005435D File Offset: 0x0005255D
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x00054365 File Offset: 0x00052565
		public bool MaintainScrollPositionOnPostback { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0005436E File Offset: 0x0005256E
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00054376 File Offset: 0x00052576
		[Directive(BuilderType = "master", AllowedOnMobilePages = false)]
		[UrlProperty("*.master")]
		public string MasterPageFile { get; set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x0005437F File Offset: 0x0005257F
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x00054387 File Offset: 0x00052587
		public string ResponseEncoding { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00054390 File Offset: 0x00052590
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x00054398 File Offset: 0x00052598
		[Browsable(false)]
		[Filterable(false)]
		public bool SmartNavigation { get; set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x000543A1 File Offset: 0x000525A1
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x000543A9 File Offset: 0x000525A9
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string Src { get; set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x000543B2 File Offset: 0x000525B2
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x000543BA File Offset: 0x000525BA
		[Filterable(false)]
		public bool Strict { get; set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x000543C3 File Offset: 0x000525C3
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x000543CB File Offset: 0x000525CB
		[Directive(AllowedOnMobilePages = false)]
		public string StylesheetTheme { get; set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x000543D4 File Offset: 0x000525D4
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x000543DC File Offset: 0x000525DC
		[Browsable(false)]
		[Filterable(false)]
		public string TargetSchema { get; set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x000543E5 File Offset: 0x000525E5
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x000543ED File Offset: 0x000525ED
		[Directive(AllowedOnMobilePages = false)]
		public string Theme { get; set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x000543F6 File Offset: 0x000525F6
		// (set) Token: 0x06000E3E RID: 3646 RVA: 0x000543FE File Offset: 0x000525FE
		[Directive(AllowedOnMobilePages = false)]
		public string Title { get; set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00054407 File Offset: 0x00052607
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x0005440F File Offset: 0x0005260F
		[Filterable(false)]
		public bool Trace { get; set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00054418 File Offset: 0x00052618
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00054420 File Offset: 0x00052620
		[Filterable(false)]
		public TraceMode TraceMode { get; set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00054429 File Offset: 0x00052629
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00054431 File Offset: 0x00052631
		[Filterable(false)]
		public Transaction Transaction { get; set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0005443A File Offset: 0x0005263A
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00054442 File Offset: 0x00052642
		public string UICulture { get; set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0005444B File Offset: 0x0005264B
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00054453 File Offset: 0x00052653
		[Filterable(false)]
		public bool ValidateRequest { get; set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0005445C File Offset: 0x0005265C
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00054464 File Offset: 0x00052664
		[Filterable(false)]
		public ViewStateEncryptionMode ViewStateEncryptionMode { get; set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x0005446D File Offset: 0x0005266D
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00054475 File Offset: 0x00052675
		[Filterable(false)]
		[TypeConverter(typeof(WarningLevelConverter))]
		public WarningLevel WarningLevel { get; set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x0005447E File Offset: 0x0005267E
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00054486 File Offset: 0x00052686
		[DefaultValue("Inherit")]
		public ClientIDMode ClientIDMode { get; set; }
	}
}
