using System;

namespace System.Web.UI.WebControls.Adapters
{
	// Token: 0x020005BE RID: 1470
	public class HideDisabledControlAdapter : WebControlAdapter
	{
		// Token: 0x06004A9B RID: 19099 RVA: 0x000F7E79 File Offset: 0x000F6079
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (!base.Control.Enabled)
			{
				return;
			}
			base.Control.Render(writer);
		}
	}
}
