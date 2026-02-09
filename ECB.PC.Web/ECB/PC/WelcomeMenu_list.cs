using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009D RID: 157
	public class WelcomeMenu_list : AdminCommonJC
	{
		// Token: 0x0600040E RID: 1038 RVA: 0x00005C10 File Offset: 0x00003E10
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0400090E RID: 2318
		protected HtmlForm form1;

		// Token: 0x0400090F RID: 2319
		protected Panel pnlButtons;

		// Token: 0x04000910 RID: 2320
		protected HiddenField hidIsUpdate;

		// Token: 0x04000911 RID: 2321
		protected HiddenField hid_search_columnId;

		// Token: 0x04000912 RID: 2322
		protected HiddenField hid_search_columnPath;

		// Token: 0x04000913 RID: 2323
		protected HiddenField hid_ModuleId;

		// Token: 0x04000914 RID: 2324
		protected HiddenField hid_WelcomeType;

		// Token: 0x04000915 RID: 2325
		protected HiddenField hid_ColumnId;

		// Token: 0x04000916 RID: 2326
		protected HiddenField hid_ColumnPath;

		// Token: 0x04000917 RID: 2327
		protected HiddenField hid_ModuleType;
	}
}
