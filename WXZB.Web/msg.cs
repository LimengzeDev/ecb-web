using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.Common;

namespace WXZB.Web
{
	// Token: 0x02000002 RID: 2
	public class msg : Page
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["t"] != null)
			{
				this.t = base.Request.QueryString["t"];
			}
			if (this.t == "reg_success")
			{
				MessageBox.ResponseScript(this, "layer.msg('注册成功...请等待管理员审核通过后登录', { icon: 1, time: 0 });");
			}
		}

		// Token: 0x04000001 RID: 1
		private string t = string.Empty;

		// Token: 0x04000002 RID: 2
		protected HtmlForm form1;
	}
}
