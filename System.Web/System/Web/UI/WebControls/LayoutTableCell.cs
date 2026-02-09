using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200044F RID: 1103
	internal sealed class LayoutTableCell : TableCell
	{
		// Token: 0x06003538 RID: 13624 RVA: 0x000AC7CA File Offset: 0x000AA9CA
		protected internal override void AddedControl(Control control, int index)
		{
			if (control.Page == null)
			{
				control.Page = this.Page;
			}
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal override void RemovedControl(Control control)
		{
		}
	}
}
