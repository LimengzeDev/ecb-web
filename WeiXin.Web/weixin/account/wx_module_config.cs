using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000009 RID: 9
	public class wx_module_config : AdminCommonJC
	{
		// Token: 0x06000022 RID: 34 RVA: 0x000035A4 File Offset: 0x000017A4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.hid_AppId.Value = AdminCommonJC.ApplicationId.ToString();
		}

		// Token: 0x0400007B RID: 123
		protected HtmlForm form1;

		// Token: 0x0400007C RID: 124
		protected Panel pnlButtons;

		// Token: 0x0400007D RID: 125
		protected Area_Basic Area_Basic1;

		// Token: 0x0400007E RID: 126
		protected HiddenField hid_AppId;
	}
}
