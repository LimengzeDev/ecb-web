using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000547 RID: 1351
	public interface IWebPartField
	{
		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060044D9 RID: 17625
		PropertyDescriptor Schema { get; }

		// Token: 0x060044DA RID: 17626
		void GetFieldValue(FieldCallback callback);
	}
}
