using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000192 RID: 402
	internal class WebService
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x000546BE File Offset: 0x000528BE
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x000546C6 File Offset: 0x000528C6
		public string Class { get; set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x000546CF File Offset: 0x000528CF
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x000546D7 File Offset: 0x000528D7
		public string CodeBehind { get; set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x000546E0 File Offset: 0x000528E0
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x000546E8 File Offset: 0x000528E8
		public bool Debug { get; set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x000546F1 File Offset: 0x000528F1
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x000546F9 File Offset: 0x000528F9
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }
	}
}
