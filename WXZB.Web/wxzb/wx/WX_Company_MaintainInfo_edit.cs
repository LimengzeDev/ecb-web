using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000035 RID: 53
	public class WX_Company_MaintainInfo_edit : AdminCommonJC
	{
		// Token: 0x0600012C RID: 300 RVA: 0x000153EC File Offset: 0x000135EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["MaintenanceId"]))
			{
				Guid.TryParse(base.Request.QueryString["MaintenanceId"], out this.MaintenanceId);
			}
			base.CheckIsHistory(false);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00015444 File Offset: 0x00013644
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(this.MaintenanceId);
			if (modelByMaintainId != null)
			{
				if (this.rbtnlistIs.SelectedValue == "1")
				{
					modelByMaintainId.IsApprove = true;
					modelByMaintainId.ApproveTime = new DateTime?(DateTime.Now);
					modelByMaintainId.ApproveUser = new Guid(base.UserId);
					modelByMaintainId.ApproveIdea = this.txtMaintenanceDescription.Text.Trim();
					WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(modelByMaintainId.MaintainId);
					if (model != null)
					{
						model.DeviceState = new int?(12);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					}
					new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId);
				}
				else
				{
					modelByMaintainId.IsApprove = false;
					modelByMaintainId.ApproveTime = new DateTime?(DateTime.Now);
					modelByMaintainId.ApproveUser = new Guid(base.UserId);
					modelByMaintainId.ApproveIdea = this.txtMaintenanceDescription.Text.Trim();
					new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId);
					WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(modelByMaintainId.MaintainId);
					if (model != null)
					{
						model.MaintenanceType = new int?(0);
						model.DeviceState = new int?(9);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					}
				}
			}
			MessageBox.ResponseScript(this, "alert('提交成功!');Close('refresh');");
		}

		// Token: 0x040002B1 RID: 689
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x040002B2 RID: 690
		protected HtmlForm form1;

		// Token: 0x040002B3 RID: 691
		protected RadioButtonList rbtnlistIs;

		// Token: 0x040002B4 RID: 692
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040002B5 RID: 693
		protected TextBox txtMaintenanceDescription;

		// Token: 0x040002B6 RID: 694
		protected Button btnSubmit;
	}
}
