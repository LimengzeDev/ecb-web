using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200002F RID: 47
	public class WX_AddNewRepair_list : AdminCommonJC
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00013D99 File Offset: 0x00011F99
		private void Bind()
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00013D9C File Offset: 0x00011F9C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00013DA8 File Offset: 0x00011FA8
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidDeviceID.Value) || string.IsNullOrEmpty(this.txtDeviceCode.Value) || string.IsNullOrEmpty(this.txtReason.Text))
			{
				MessageBox.Show(this, "请填写完整保修单再提交！");
			}
			else
			{
				Guid guid = Guid.NewGuid();
				this.modelMaintenanceInfo.MaintenanceId = guid;
				this.modelMaintenanceInfo.DeviceId = new Guid(this.hidDeviceID.Value);
				this.modelMaintenanceInfo.RepairUser = new Guid(base.UserId);
				this.modelMaintenanceInfo.RepairTime = new DateTime?(DateTime.Now);
				this.modelMaintenanceInfo.FaultyDescription = this.txtReason.Text;
				this.modelMaintenanceInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelMaintenanceInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMaintenanceInfo.IsMaintenanceFinish = false;
				this.modelMaintenanceInfo.IsAccept = false;
				this.modelMaintenanceInfo.DeviceState = new int?(1);
				this.modelMaintenanceInfo.RepairCode = this.bllMaintenanceInfo.GetNewRepairCode(base.modelAreaUser.ColumnID);
				this.modelMaintenanceInfo.MaintenanceType = new int?(0);
				this.modelMaintainRecord.Id = Guid.NewGuid();
				this.modelMaintainRecord.MaintainId = guid;
				this.modelMaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
				this.modelMaintainRecord.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelMaintainRecord.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelMaintainRecord.UserId = new Guid(base.UserId);
				this.modelMaintainRecord.Time = this.modelMaintenanceInfo.RepairTime;
				this.modelMaintainRecord.Summary = "新增报修";
				this.modelDeviceInfo = this.bllDevice.GetModel(new Guid(this.hidDeviceID.Value));
				this.modelDeviceInfo.DeviceState = new int?(1);
				if (this.bllMaintenanceInfo.Add(this.modelMaintenanceInfo) && this.bllDevice.Update(this.modelDeviceInfo) && this.bllMaintainRecord.Add(this.modelMaintainRecord))
				{
					this.lblBrand.Text = "";
					this.lblSite.Text = "";
					this.lblType.Text = "";
					this.txtDeviceCode.Value = "";
					this.txtReason.Text = "";
					this.o_DeviceCodeName.Value = "";
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('添加成功!'); Clear(); </script>");
				}
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000140B4 File Offset: 0x000122B4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtDeviceCode.Value.ToString()))
			{
				MessageBox.Show(this, "请输入设备编号");
			}
			else
			{
				int columnID = base.modelAreaUser.ColumnID;
				DataTable dataTable = this.bllDevice.GetList(string.Concat(new string[]
				{
					"ColumnId = ",
					columnID.ToString(),
					" and DeviceState = '",
					0.ToString(),
					"' and  DeviceCode ='",
					this.txtDeviceCode.Value.ToString(),
					"'  "
				})).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					Guid id = new Guid(dataRow["Id"].ToString());
					this.hidDeviceID.Value = dataRow["Id"].ToString();
					this.o_DeviceCodeName.Value = dataRow["DeviceName"].ToString();
					this.lblType.Text = this.bllDevice.GetTypeName(id);
					this.lblBrand.Text = this.bllDevice.GetBrandName(id);
					this.lblSite.Text = this.bllDevice.GetSiteName(id);
				}
				else
				{
					this.lblType.Text = "";
					this.lblSite.Text = "";
					this.lblBrand.Text = "";
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "mgs", "<script> alert('无法找到对应装备!'); Clear(); </script>");
				}
			}
		}

		// Token: 0x04000261 RID: 609
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000262 RID: 610
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000263 RID: 611
		private WXZB.BLL.ZB_DeviceInfo bllDevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000264 RID: 612
		private WXZB.Model.ZB_DeviceInfo modelDeviceInfo = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000265 RID: 613
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x04000266 RID: 614
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x04000267 RID: 615
		public string strDeviceIdHid = string.Empty;

		// Token: 0x04000268 RID: 616
		protected HtmlForm form1;

		// Token: 0x04000269 RID: 617
		protected HtmlTableRow devicecode;

		// Token: 0x0400026A RID: 618
		protected HtmlInputText txtDeviceCode;

		// Token: 0x0400026B RID: 619
		protected Button btnSearch;

		// Token: 0x0400026C RID: 620
		protected HtmlInputText o_DeviceCodeName;

		// Token: 0x0400026D RID: 621
		protected Label lblType;

		// Token: 0x0400026E RID: 622
		protected Label lblBrand;

		// Token: 0x0400026F RID: 623
		protected Label lblSite;

		// Token: 0x04000270 RID: 624
		protected TextBox txtReason;

		// Token: 0x04000271 RID: 625
		protected HiddenField hidDeviceID;

		// Token: 0x04000272 RID: 626
		protected Button btnAdd;

		// Token: 0x04000273 RID: 627
		protected Panel pnlButtons;
	}
}
