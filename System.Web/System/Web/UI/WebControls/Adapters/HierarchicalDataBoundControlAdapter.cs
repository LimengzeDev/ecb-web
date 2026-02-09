using System;

namespace System.Web.UI.WebControls.Adapters
{
	// Token: 0x020005BF RID: 1471
	public class HierarchicalDataBoundControlAdapter : WebControlAdapter
	{
		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06004A9D RID: 19101 RVA: 0x000F7E95 File Offset: 0x000F6095
		protected new HierarchicalDataBoundControl Control
		{
			get
			{
				return (HierarchicalDataBoundControl)base.Control;
			}
		}

		// Token: 0x06004A9E RID: 19102 RVA: 0x000F7EA2 File Offset: 0x000F60A2
		protected internal virtual void PerformDataBinding()
		{
			this.Control.PerformDataBinding();
		}
	}
}
