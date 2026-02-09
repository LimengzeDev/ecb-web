using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000481 RID: 1153
	public class MultiViewControlBuilder : ControlBuilder
	{
		// Token: 0x06003934 RID: 14644 RVA: 0x000BA1F5 File Offset: 0x000B83F5
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			if (subBuilder is CodeBlockBuilder)
			{
				throw new Exception(SR.GetString("Multiview_rendering_block_not_allowed"));
			}
			base.AppendSubBuilder(subBuilder);
		}
	}
}
