using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000175 RID: 373
	internal class Assembly
	{
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00053BB3 File Offset: 0x00051DB3
		// (set) Token: 0x06000D38 RID: 3384 RVA: 0x00053BBB File Offset: 0x00051DBB
		[Filterable(false)]
		public string Name { get; set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00053BC4 File Offset: 0x00051DC4
		// (set) Token: 0x06000D3A RID: 3386 RVA: 0x00053BCC File Offset: 0x00051DCC
		[Filterable(false)]
		[Directive(ServerLanguageExtensions = true)]
		[UrlProperty]
		public string Src { get; set; }
	}
}
