using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000004 RID: 4
	public class application_list : AdminCommonJC
	{
		// Token: 0x0600000B RID: 11 RVA: 0x000029F5 File Offset: 0x00000BF5
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindgvData();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002A08 File Offset: 0x00000C08
		private void BindgvData()
		{
			string strWhere = "";
			this.gvData.DataSource = this.bll_applications.GetList(strWhere);
			this.gvData.DataBind();
		}

		// Token: 0x04000023 RID: 35
		private aspnet_Applications bll_applications = new aspnet_Applications();

		// Token: 0x04000024 RID: 36
		protected HtmlForm form1;

		// Token: 0x04000025 RID: 37
		protected GridView gvData;
	}
}
