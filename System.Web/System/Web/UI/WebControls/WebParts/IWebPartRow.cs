using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200054A RID: 1354
	public interface IWebPartRow
	{
		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x060044EE RID: 17646
		PropertyDescriptorCollection Schema { get; }

		// Token: 0x060044EF RID: 17647
		void GetRowData(RowCallback callback);
	}
}
