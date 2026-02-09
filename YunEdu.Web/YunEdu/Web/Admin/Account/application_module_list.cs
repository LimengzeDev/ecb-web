using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000006 RID: 6
	public class application_module_list : AdminCommonJC
	{
		// Token: 0x0600001A RID: 26 RVA: 0x00002EF5 File Offset: 0x000010F5
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected HiddenField hid_AppId;

		// Token: 0x04000031 RID: 49
		protected HiddenField hid_AppName;
	}
}
