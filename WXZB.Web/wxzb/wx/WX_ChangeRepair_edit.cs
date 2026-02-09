using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000034 RID: 52
	public class WX_ChangeRepair_edit : AdminCommonJC
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00014E9C File Offset: 0x0001309C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["maintenanceid"]))
			{
				Guid.TryParse(base.Request.QueryString["maintenanceid"], out this.MaintenanceId);
			}
			base.CheckIsHistory(false);
			this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(this.MaintenanceId);
			if (!base.IsPostBack)
			{
				this.ShowInfo(this.MaintenanceId);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00014F24 File Offset: 0x00013124
		private void ShowInfo(Guid MaintenanceId)
		{
			DataTable dataTable;
			if (base.modelAreaUser.ColumnDepth > 2)
			{
				dataTable = new WXZB.BLL.ZB_Companiess().GetList("ColumnId=" + base.modelAreaUser.ColumnPath.Split(new char[]
				{
					'|'
				})[2]).Tables[0];
			}
			else
			{
				dataTable = new DataTable();
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				ListItem listItem = new ListItem(dataRow["Name"].ToString(), dataRow["Id"].ToString());
				listItem.Attributes.Add("tel", dataRow["ContactPhone"].ToString());
				this.ddlEnterprise.Items.Add(listItem);
			}
			this.ddlEnterprise.Items.Insert(0, new ListItem("==请选择==", ""));
			WXZB.Model.ZB_Company_MaintainInfo modelByMaintainId = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(this.modelMaintenanceInfo.MaintenanceId);
			if (modelByMaintainId != null)
			{
				this.ddlEnterprise.SelectedValue = modelByMaintainId.CompaniessId.ToString();
				Guid companiessId = modelByMaintainId.CompaniessId;
				bool flag = 1 == 0;
				WXZB.Model.ZB_Companiess model = new WXZB.BLL.ZB_Companiess().GetModel(modelByMaintainId.CompaniessId);
				if (model != null)
				{
					this.lblPhone.Text = model.ContactPhone;
				}
			}
			this.txtDesc.Text = this.modelMaintenanceInfo.FaultyDescription;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00015108 File Offset: 0x00013308
		protected void btnSubimt_Click(object sender, EventArgs e)
		{
			WXZB.Model.ZB_Companiess model = new WXZB.BLL.ZB_Companiess().GetModel(new Guid(this.ddlEnterprise.SelectedValue));
			if (model != null)
			{
				if (this.modelMaintenanceInfo != null && this.modelMaintenanceInfo.MaintenanceUser == new Guid(base.UserId))
				{
					this.modelMaintenanceInfo.FaultyDescription = this.txtDesc.Text;
					this.modelMaintenanceInfo.MaintenanceType = new int?(1);
					this.modelMaintenanceInfo.DeviceState = new int?(7);
					this.bllMaintenanceInfo.Update(this.modelMaintenanceInfo);
					WXZB.Model.ZB_Company_MaintainInfo zb_Company_MaintainInfo = new WXZB.BLL.ZB_Company_MaintainInfo().GetModelByMaintainId(this.modelMaintenanceInfo.MaintenanceId);
					if (zb_Company_MaintainInfo == null)
					{
						zb_Company_MaintainInfo = new WXZB.Model.ZB_Company_MaintainInfo();
					}
					zb_Company_MaintainInfo.MaintainId = this.modelMaintenanceInfo.MaintenanceId;
					zb_Company_MaintainInfo.SubmitCompanyTime = new DateTime?(DateTime.Now);
					zb_Company_MaintainInfo.CompaniessId = model.Id;
					zb_Company_MaintainInfo.ApproveIdea = null;
					zb_Company_MaintainInfo.ApproveTime = null;
					zb_Company_MaintainInfo.ApproveUser = Guid.Empty;
					zb_Company_MaintainInfo.IsApprove = false;
					if (zb_Company_MaintainInfo.Id == Guid.Empty)
					{
						zb_Company_MaintainInfo.Id = Guid.NewGuid();
						new WXZB.BLL.ZB_Company_MaintainInfo().Add(zb_Company_MaintainInfo);
					}
					else
					{
						new WXZB.BLL.ZB_Company_MaintainInfo().Update(zb_Company_MaintainInfo);
					}
					WXZB.Model.ZB_MaintainRecord zb_MaintainRecord = new WXZB.Model.ZB_MaintainRecord();
					zb_MaintainRecord.Id = Guid.NewGuid();
					zb_MaintainRecord.MaintainId = this.modelMaintenanceInfo.MaintenanceId;
					zb_MaintainRecord.DeviceState = this.modelMaintenanceInfo.DeviceState;
					zb_MaintainRecord.Summary = "维修转报：" + model.Name + " " + model.ContactPhone;
					zb_MaintainRecord.ColumnId = this.modelMaintenanceInfo.ColumnId;
					zb_MaintainRecord.ColumnPath = this.modelMaintenanceInfo.ColumnPath;
					zb_MaintainRecord.UserId = new Guid(base.UserId);
					zb_MaintainRecord.Time = new DateTime?(DateTime.Now);
					new WXZB.BLL.ZB_MaintainRecord().Add(zb_MaintainRecord);
					MessageBox.ResponseScript(this, "alert('转报成功!');Close('refresh');");
				}
			}
			else
			{
				MessageBox.Show(this, "公司不存在！请刷新加载页面");
			}
		}

		// Token: 0x0400029D RID: 669
		private Guid MaintenanceId = Guid.Empty;

		// Token: 0x0400029E RID: 670
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400029F RID: 671
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002A0 RID: 672
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002A1 RID: 673
		private WXZB.Model.ZB_MaintenanceInfo modelmainten = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040002A2 RID: 674
		private WXZB.BLL.ZB_Company_MaintainInfo bllcomMaintain = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x040002A3 RID: 675
		private WXZB.Model.ZB_Company_MaintainInfo modelcomMaintain = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x040002A4 RID: 676
		private aspnet_Membership bll_membership = new aspnet_Membership();

		// Token: 0x040002A5 RID: 677
		private aspnet_Users bll_users = new aspnet_Users();

		// Token: 0x040002A6 RID: 678
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x040002A7 RID: 679
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x040002A8 RID: 680
		private WXZB.BLL.ZB_DeviceInfo bllDevice = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040002A9 RID: 681
		private WXZB.Model.ZB_DeviceInfo modelDevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040002AA RID: 682
		protected HtmlForm form1;

		// Token: 0x040002AB RID: 683
		protected DropDownList ddlEnterprise;

		// Token: 0x040002AC RID: 684
		protected Label lblPhone;

		// Token: 0x040002AD RID: 685
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040002AE RID: 686
		protected TextBox txtDesc;

		// Token: 0x040002AF RID: 687
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040002B0 RID: 688
		protected Button btnSubimt;
	}
}
