using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200002C RID: 44
	public class WX_RepairRespond_detail : AdminCommonJC
	{
		// Token: 0x06000104 RID: 260 RVA: 0x00012AC0 File Offset: 0x00010CC0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.guidMaintainInfo);
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00012B10 File Offset: 0x00010D10
		protected void btnResponse_Click(object sender, EventArgs e)
		{
			this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(this.guidMaintainInfo);
			this.modelMaintenanceInfo.IsResponse = true;
			this.modelMaintenanceInfo.ResponseTime = new DateTime?(DateTime.Now);
			this.modelMaintenanceInfo.MaintenanceUser = new Guid(base.UserId);
			if (base.RoleList.Contains("QyUser"))
			{
				this.modelMaintenanceInfo.DeviceState = new int?(10);
			}
			else
			{
				this.modelMaintenanceInfo.DeviceState = new int?(2);
			}
			this.modelDeviceInfo = this.bllDeviceInfo.GetModel(this.modelMaintenanceInfo.DeviceId);
			if (this.modelDeviceInfo != null)
			{
				this.modelDeviceInfo.DeviceState = new int?(2);
				this.bllDeviceInfo.Update(this.modelDeviceInfo);
			}
			this.modelMaintainRecord.Id = Guid.NewGuid();
			this.modelMaintainRecord.MaintainId = this.modelMaintenanceInfo.DeviceId;
			this.modelMaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
			this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.modelMaintainRecord.UserId = new Guid(base.UserId);
			this.modelMaintainRecord.Time = new DateTime?(DateTime.Now);
			this.modelMaintainRecord.Summary = "响应维修";
			if (this.bllMaintenanceInfo.Update(this.modelMaintenanceInfo) && this.bllMaintainRecord.Add(this.modelMaintainRecord))
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "close", "<script>alert('响应成功！');CloseBox(1);</script>");
			}
		}

		// Token: 0x0400022E RID: 558
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400022F RID: 559
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000230 RID: 560
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000231 RID: 561
		private WXZB.BLL.ZB_DeviceInfo bllDeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000232 RID: 562
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x04000233 RID: 563
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x04000234 RID: 564
		private Guid guidMaintainInfo = Guid.Empty;

		// Token: 0x04000235 RID: 565
		protected HtmlForm form1;

		// Token: 0x04000236 RID: 566
		protected Button btnResponse;
	}
}
