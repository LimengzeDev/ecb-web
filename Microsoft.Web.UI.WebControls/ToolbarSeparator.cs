using System;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000018 RID: 24
	public class ToolbarSeparator : ToolbarItem
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00006BF8 File Offset: 0x00005BF8
		protected override string UpLevelTag
		{
			get
			{
				return "ToolbarSeparator";
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006C0C File Offset: 0x00005C0C
		protected override void DownLevelContent(HtmlTextWriter writer)
		{
			if (base.Orientation == Orientation.Horizontal)
			{
				writer.Write("<span disabled=\"true\">|</span>");
				return;
			}
			writer.Write("<hr>");
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006C38 File Offset: 0x00005C38
		protected override void DesignerContent(HtmlTextWriter writer)
		{
			if (base.Orientation == Orientation.Horizontal)
			{
				writer.Write("<span style=\"border-left-style:solid;border-right-style:solid;border-left-width:1px;border-right-width:1px;border-color:#999999;border-right-color:#ffffff;width:2px;overflow:hidden;margin-left:2px;margin-right:2px\">&nbsp;</span>");
				return;
			}
			writer.Write("<hr>");
		}
	}
}
