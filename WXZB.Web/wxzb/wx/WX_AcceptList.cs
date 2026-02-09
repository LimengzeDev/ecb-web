using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200002D RID: 45
	public class WX_AcceptList : AdminCommonJC
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00012D60 File Offset: 0x00010F60
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00012D8C File Offset: 0x00010F8C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ZB_MaintenanceInfo.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.txtName.Text.Trim()))
			{
				string selectedValue = this.ddlType.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (selectedValue == "3")
							{
								stringBuilder.AppendFormat(" and DeviceId in (select Id from ZB_DeviceInfo where DeviceCode like '%{0}%' )", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" and DeviceId in (select Id from ZB_DeviceInfo where DeviceName like '%{0}%' )", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND RepairCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
					}
				}
			}
			if (this.ddlStatus.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and ZB_MaintenanceInfo.DeviceState={0}", this.ddlStatus.SelectedValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00012ECC File Offset: 0x000110CC
		private void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPage.SelectedValue);
			this.AspNetPager1.RecordCount = new WXZB.BLL.ZB_MaintenanceInfo().GetRecordCount(this.GetWhere().ToString());
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo left join ZB_DeviceInfo  on ZB_MaintenanceInfo.DeviceId=ZB_DeviceInfo.id", Convert.ToInt32(this.ddlPage.SelectedValue), this.AspNetPager1.CurrentPageIndex, "MaintenanceId,MaintenanceUser,DeviceId,RepairCode,RepairTime,MaintenanceFinishTime,ZB_MaintenanceInfo.DeviceState,SiteId,DeviceCode,DeviceName", this.GetWhere(), "case ZB_MaintenanceInfo.DeviceState when 3 then 0 else 1 end,RepairTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00012F65 File Offset: 0x00011165
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00012F6F File Offset: 0x0001116F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00012F7C File Offset: 0x0001117C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblUser");
				Label label2 = (Label)e.Row.FindControl("lblArea");
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Guid userId;
				if (Guid.TryParse(dataRowView["MaintenanceUser"].ToString(), out userId))
				{
					label.Text = new aspnet_Users().GetCName(userId);
				}
				this.model_MaintenaceInfo = this.bllmainten.GetModel(new Guid(dataRowView["MaintenanceId"].ToString()));
				if (this.model_MaintenaceInfo.MaintenanceType == 1)
				{
					this.modelCompany_MaitainInfo = this.bllCompany_MaitainInfo.GetModelByMaintainId(this.model_MaintenaceInfo.MaintenanceId);
					bool flag;
					if (this.modelCompany_MaitainInfo != null)
					{
						Guid companiessId = this.modelCompany_MaitainInfo.CompaniessId;
						flag = !(this.modelCompany_MaitainInfo.CompaniessId != Guid.Empty);
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						label2.Text = new WXZB.BLL.ZB_Companiess().GetModel(this.modelCompany_MaitainInfo.CompaniessId).Name;
					}
					else
					{
						label2.Text = "未知企业";
					}
				}
				else if (this.model_MaintenaceInfo.MaintenanceType == 0)
				{
					label2.Text = new BM_Areas().GetModel(Convert.ToInt32(this.model_MaintenaceInfo.ColumnId)).AreaName;
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnAccept");
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("btnDetail");
				if (dataRowView["DeviceState"].ToString() == 3.ToString())
				{
					linkButton.Attributes.Add("onclick", "Accept('" + dataRowView["MaintenanceId"] + "')");
					linkButton.Visible = true;
					linkButton2.Visible = false;
				}
				else
				{
					linkButton.Visible = false;
					linkButton2.Visible = true;
				}
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000131F8 File Offset: 0x000113F8
		public string SumMoney(Guid MaintenanceId)
		{
			string result;
			if (this.bll_SettleMent.Exists(MaintenanceId))
			{
				result = this.bll_SettleMent.GetMoneyCount(MaintenanceId).ToString();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x04000237 RID: 567
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000238 RID: 568
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenaceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000239 RID: 569
		private WXZB.BLL.ZB_SettleMent bll_SettleMent = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x0400023A RID: 570
		private WXZB.BLL.ZB_Company_MaintainInfo bllCompany_MaitainInfo = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x0400023B RID: 571
		private WXZB.Model.ZB_Company_MaintainInfo modelCompany_MaitainInfo = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x0400023C RID: 572
		protected HtmlForm form1;

		// Token: 0x0400023D RID: 573
		protected Panel pnlSelect;

		// Token: 0x0400023E RID: 574
		protected DropDownList ddlPage;

		// Token: 0x0400023F RID: 575
		protected DropDownList ddlStatus;

		// Token: 0x04000240 RID: 576
		protected DropDownList ddlType;

		// Token: 0x04000241 RID: 577
		protected TextBox txtName;

		// Token: 0x04000242 RID: 578
		protected Button btnSearch;

		// Token: 0x04000243 RID: 579
		protected GridView gvInfo;

		// Token: 0x04000244 RID: 580
		protected AspNetPager AspNetPager1;
	}
}
