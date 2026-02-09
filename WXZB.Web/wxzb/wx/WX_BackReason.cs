using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000031 RID: 49
	public class WX_BackReason : AdminCommonJC
	{
		// Token: 0x0600011B RID: 283 RVA: 0x000142F8 File Offset: 0x000124F8
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid maintenanceId;
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]) && Guid.TryParse(base.Request.QueryString["id"], out maintenanceId))
			{
				base.CheckIsHistory(false);
				this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(maintenanceId);
				if (this.modelMaintenanceInfo != null && this.modelMaintenanceInfo.ComBackReason != "")
				{
					this.lblReason.Text = this.modelMaintenanceInfo.ComBackReason;
				}
			}
		}

		// Token: 0x04000275 RID: 629
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000276 RID: 630
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000277 RID: 631
		protected HtmlForm form1;

		// Token: 0x04000278 RID: 632
		protected Label lblReason;
	}
}
