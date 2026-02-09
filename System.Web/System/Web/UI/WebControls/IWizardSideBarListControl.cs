using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044A RID: 1098
	internal interface IWizardSideBarListControl
	{
		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06003515 RID: 13589
		// (set) Token: 0x06003516 RID: 13590
		object DataSource { get; set; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06003517 RID: 13591
		IEnumerable Items { get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06003518 RID: 13592
		// (set) Token: 0x06003519 RID: 13593
		ITemplate ItemTemplate { get; set; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x0600351A RID: 13594
		// (set) Token: 0x0600351B RID: 13595
		int SelectedIndex { get; set; }

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x0600351C RID: 13596
		// (remove) Token: 0x0600351D RID: 13597
		event CommandEventHandler ItemCommand;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x0600351E RID: 13598
		// (remove) Token: 0x0600351F RID: 13599
		event EventHandler<WizardSideBarListControlItemEventArgs> ItemDataBound;

		// Token: 0x06003520 RID: 13600
		void DataBind();
	}
}
