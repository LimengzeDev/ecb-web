using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000024 RID: 36
	internal class MultiPageControlBuilder : FilterControlBuilder
	{
		// Token: 0x06000235 RID: 565 RVA: 0x0000B088 File Offset: 0x0000A088
		protected override void FillTagTypeTable()
		{
			base.Add("PageView", typeof(PageView));
		}
	}
}
