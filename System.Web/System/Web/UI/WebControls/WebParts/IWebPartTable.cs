using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200054B RID: 1355
	public interface IWebPartTable
	{
		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x060044F0 RID: 17648
		PropertyDescriptorCollection Schema { get; }

		// Token: 0x060044F1 RID: 17649
		void GetTableData(TableCallback callback);
	}
}
