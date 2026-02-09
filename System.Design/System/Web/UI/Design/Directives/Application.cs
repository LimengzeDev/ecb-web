using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000172 RID: 370
	internal class Application
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00053B45 File Offset: 0x00051D45
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x00053B4D File Offset: 0x00051D4D
		[Browsable(false)]
		[Filterable(false)]
		public string ClassName { get; set; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00053B56 File Offset: 0x00051D56
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x00053B5E File Offset: 0x00051D5E
		public string CodeBehind { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00053B67 File Offset: 0x00051D67
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x00053B6F File Offset: 0x00051D6F
		[Filterable(false)]
		[Directive(RenameType = "class")]
		public string Inherits { get; set; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00053B78 File Offset: 0x00051D78
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x00053B80 File Offset: 0x00051D80
		[Filterable(false)]
		[ReadOnly(true)]
		[Directive(ServerLanguageNames = true)]
		public string Language { get; set; }
	}
}
