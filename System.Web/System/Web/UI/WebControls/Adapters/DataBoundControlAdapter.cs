using System;
using System.Collections;

namespace System.Web.UI.WebControls.Adapters
{
	// Token: 0x020005BD RID: 1469
	public class DataBoundControlAdapter : WebControlAdapter
	{
		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06004A98 RID: 19096 RVA: 0x000F7E56 File Offset: 0x000F6056
		protected new DataBoundControl Control
		{
			get
			{
				return (DataBoundControl)base.Control;
			}
		}

		// Token: 0x06004A99 RID: 19097 RVA: 0x000F7E63 File Offset: 0x000F6063
		protected internal virtual void PerformDataBinding(IEnumerable data)
		{
			this.Control.PerformDataBinding(data);
		}
	}
}
