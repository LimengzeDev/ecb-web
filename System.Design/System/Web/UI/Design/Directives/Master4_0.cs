using System;
using System.ComponentModel;

namespace System.Web.UI.Design.Directives
{
	// Token: 0x0200017F RID: 383
	[SchemaElementName("Master")]
	internal class Master4_0 : Master
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00053F72 File Offset: 0x00052172
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x00053F7A File Offset: 0x0005217A
		[Browsable(false)]
		[Filterable(false)]
		public string Description { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00053F83 File Offset: 0x00052183
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x00053F8B File Offset: 0x0005218B
		[DefaultValue("Inherit")]
		public ClientIDMode ClientIDMode { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00053F94 File Offset: 0x00052194
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00053F9C File Offset: 0x0005219C
		public ViewStateMode ViewStateMode { get; set; }
	}
}
