using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000038 RID: 56
	public class WX_County_MaintainInfo_list : AdminCommonJC
	{
		// Token: 0x06000139 RID: 313 RVA: 0x00015B2C File Offset: 0x00013D2C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00015B58 File Offset: 0x00013D58
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"ZB_MaintenanceInfo.ColumnPath LIKE '",
				base.modelAreaUser.ColumnPath,
				"%' AND (ZB_MaintenanceInfo.DeviceState=",
				12,
				" or ZB_MaintenanceInfo.DeviceState=",
				13,
				")"
			}));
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
								stringBuilder.AppendFormat(" AND DeviceCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat(" AND CHARINDEX('{0}',DeviceName)>0", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat(" AND RepairCode='{0}'", DataSecurity.FilteSQLStrAll(this.txtName.Text.Trim()));
					}
				}
			}
			return stringBuilder;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00015C90 File Offset: 0x00013E90
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId left join ZB_Company_MaintainInfo on ZB_MaintenanceInfo.MaintenanceId=ZB_Company_MaintainInfo.MaintainId", this.GetWhere().ToString(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId left join ZB_Company_MaintainInfo on ZB_MaintenanceInfo.MaintenanceId=ZB_Company_MaintainInfo.MaintainId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "MaintenanceId,DeviceId,RepairCode,RepairTime,MaintenanceFinishTime,ZB_MaintenanceInfo.DeviceState,SitePath,DeviceCode,DeviceName,ApplyClearingState", this.GetWhere().ToString(), "case ZB_MaintenanceInfo.DeviceState when 7 then 0 else 1 end ,RepairTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00015D0E File Offset: 0x00013F0E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00015D18 File Offset: 0x00013F18
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00015D24 File Offset: 0x00013F24
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				HtmlInputButton htmlInputButton = (HtmlInputButton)e.Row.FindControl("btnEdit");
				HtmlInputButton htmlInputButton2 = (HtmlInputButton)e.Row.FindControl("btnView");
				CommonEnum.WXState wxstate = (CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), DataBinder.Eval(e.Row.DataItem, "DeviceState").ToString());
				if (wxstate == CommonEnum.WXState.wait_county_response)
				{
					htmlInputButton.Visible = true;
					htmlInputButton2.Visible = false;
				}
				else
				{
					htmlInputButton.Visible = false;
					htmlInputButton2.Visible = true;
				}
				HtmlInputButton htmlInputButton3 = (HtmlInputButton)e.Row.FindControl("btnReason");
				if (!string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString()))
				{
					string g = this.gvInfo.DataKeys[e.Row.RowIndex].Value.ToString();
					this.modelMaintenanceInfo = this.bllMaintenanceInfo.GetModel(new Guid(g));
					if (this.modelMaintenanceInfo.DeviceState == 11)
					{
						htmlInputButton3.Visible = true;
					}
					else
					{
						htmlInputButton3.Visible = false;
					}
				}
			}
		}

		// Token: 0x040002C6 RID: 710
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002C7 RID: 711
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040002C8 RID: 712
		protected HtmlForm form1;

		// Token: 0x040002C9 RID: 713
		protected Panel pnlSelect;

		// Token: 0x040002CA RID: 714
		protected DropDownList ddlType;

		// Token: 0x040002CB RID: 715
		protected TextBox txtName;

		// Token: 0x040002CC RID: 716
		protected Button btnSearch;

		// Token: 0x040002CD RID: 717
		protected GridView gvInfo;

		// Token: 0x040002CE RID: 718
		protected AspNetPager AspNetPager1;
	}
}
