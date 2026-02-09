using System;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x02000173 RID: 371
	[SchemaElementName("Application")]
	internal class Application2_0 : Application
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00053B89 File Offset: 0x00051D89
		// (set) Token: 0x06000D32 RID: 3378 RVA: 0x00053B91 File Offset: 0x00051D91
		[Filterable(false)]
		public string Description { get; set; }
	}
}
