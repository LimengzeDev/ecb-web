using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000037 RID: 55
	public class WX_County_MaintainInfo_edit : AdminCommonJC
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00015958 File Offset: 0x00013B58
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["MaintenanceId"]))
			{
				Guid.TryParse(base.Request.QueryString["MaintenanceId"], out this.MaintenanceId);
			}
			base.CheckIsHistory(false);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000159B0 File Offset: 0x00013BB0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(this.MaintenanceId);
			if (modelByMaintainId != null)
			{
				if (this.rbtnlistIs.SelectedValue == "1")
				{
					modelByMaintainId.IsCountyApprove = true;
					modelByMaintainId.CountyApproveTime = new DateTime?(DateTime.Now);
					modelByMaintainId.CountyApproveUser = new Guid(base.UserId);
					modelByMaintainId.CountyApproveIdea = this.txtMaintenanceDescription.Text.Trim();
					WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(modelByMaintainId.MaintainId);
					if (model != null)
					{
						model.DeviceState = new int?(6);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					}
					new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId);
				}
				else
				{
					modelByMaintainId.IsCountyApprove = false;
					modelByMaintainId.CountyApproveTime = new DateTime?(DateTime.Now);
					modelByMaintainId.CountyApproveUser = new Guid(base.UserId);
					modelByMaintainId.CountyApproveIdea = this.txtMaintenanceDescription.Text.Trim();
					new WXZB.BLL.ZB_Company_MaintainInfo().Update(modelByMaintainId);
					WXZB.Model.ZB_MaintenanceInfo model = new WXZB.BLL.ZB_MaintenanceInfo().GetModel(modelByMaintainId.MaintainId);
					if (model != null)
					{
						model.DeviceState = new int?(13);
						new WXZB.BLL.ZB_MaintenanceInfo().Update(model);
					}
				}
			}
			MessageBox.ResponseScript(this, "alert('提交成功!');Close('refresh');");
		}

		// Token: 0x040002C0 RID: 704
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x040002C1 RID: 705
		protected HtmlForm form1;

		// Token: 0x040002C2 RID: 706
		protected RadioButtonList rbtnlistIs;

		// Token: 0x040002C3 RID: 707
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040002C4 RID: 708
		protected TextBox txtMaintenanceDescription;

		// Token: 0x040002C5 RID: 709
		protected Button btnSubmit;
	}
}
