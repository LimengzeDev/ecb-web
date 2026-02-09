using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x0200001C RID: 28
	public class ZB_Project_CheckInfo : AdminCommonJC
	{
		// Token: 0x06000088 RID: 136 RVA: 0x0000B09C File Offset: 0x0000929C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
				{
					this.model_Project = this.bll_Project.GetModel(new Guid(base.Request.QueryString["Id"]));
					if (this.model_Project != null)
					{
						this.model_Membership = this.bll_Membership.GetModel(this.model_Project.CheckUserId);
						if (this.model_Membership != null)
						{
							this.lblName.Text = this.model_Membership.CName;
						}
						this.lblDate.Text = this.model_Project.CheckTime.Value.ToString("yyyy-MM-dd");
						this.lblDesc.Text = this.model_Project.CheckComment.ToString();
					}
				}
			}
		}

		// Token: 0x0400013D RID: 317
		private WXZB.Model.ZB_Project model_Project = new WXZB.Model.ZB_Project();

		// Token: 0x0400013E RID: 318
		private WXZB.BLL.ZB_Project bll_Project = new WXZB.BLL.ZB_Project();

		// Token: 0x0400013F RID: 319
		private YunEdu.BLL.aspnet_Membership bll_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000140 RID: 320
		private YunEdu.Model.aspnet_Membership model_Membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000141 RID: 321
		protected HtmlForm form1;

		// Token: 0x04000142 RID: 322
		protected Label lblName;

		// Token: 0x04000143 RID: 323
		protected Label lblDate;

		// Token: 0x04000144 RID: 324
		protected Label lblDesc;
	}
}
