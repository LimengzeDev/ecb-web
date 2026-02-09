using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000516 RID: 1302
	[SupportsEventValidation]
	internal class WizardDefaultInnerTable : Table
	{
		// Token: 0x06004229 RID: 16937 RVA: 0x000D8455 File Offset: 0x000D6655
		internal WizardDefaultInnerTable()
		{
			base.PreventAutoID();
			this.CellPadding = 0;
			this.CellSpacing = 0;
		}
	}
}
