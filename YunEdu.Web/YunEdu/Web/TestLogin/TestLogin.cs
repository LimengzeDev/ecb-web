using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.SSO;

namespace YunEdu.Web.TestLogin
{
	// Token: 0x02000239 RID: 569
	public class TestLogin : Page
	{
		// Token: 0x060010AB RID: 4267 RVA: 0x00152938 File Offset: 0x00150B38
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				NengLongOAService.ResponseModel responseModel = NengLongOAService.Login("ceshi01", "yxt189");
				if (responseModel.isLogin)
				{
					string url = NengLongOAService.Domain + responseModel.redirectUrl;
					base.Response.Redirect(url);
					return;
				}
				this.Label1.Text = responseModel.resultMsg;
			}
		}

		// Token: 0x0400202A RID: 8234
		protected HtmlForm form1;

		// Token: 0x0400202B RID: 8235
		protected Label Label1;
	}
}
