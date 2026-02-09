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
	// Token: 0x02000036 RID: 54
	public class WX_Company_MaintainInfo_list : AdminCommonJC
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000155CC File Offset: 0x000137CC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000155F8 File Offset: 0x000137F8
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				"ZB_MaintenanceInfo.ColumnId=",
				base.modelAreaUser.ColumnID,
				" AND (MaintenanceType=",
				1,
				" )"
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

		// Token: 0x06000131 RID: 305 RVA: 0x00015720 File Offset: 0x00013920
		private void Bind()
		{
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId left join ZB_Company_MaintainInfo on ZB_MaintenanceInfo.MaintenanceId=ZB_Company_MaintainInfo.MaintainId", this.GetWhere().ToString(), null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo LEFT JOIN dbo.ZB_DeviceInfo ON ZB_DeviceInfo.Id=ZB_MaintenanceInfo.DeviceId left join ZB_Company_MaintainInfo on ZB_MaintenanceInfo.MaintenanceId=ZB_Company_MaintainInfo.MaintainId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "MaintenanceId,DeviceId,RepairCode,RepairTime,MaintenanceFinishTime,ZB_MaintenanceInfo.DeviceState,SitePath,DeviceCode,DeviceName,ApplyClearingState", this.GetWhere().ToString(), "case ZB_MaintenanceInfo.DeviceState when 7 then 0 when 4 then 99 else ZB_MaintenanceInfo.DeviceState end,RepairTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001579E File Offset: 0x0001399E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000157A8 File Offset: 0x000139A8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000157B4 File Offset: 0x000139B4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				HtmlInputButton htmlInputButton = (HtmlInputButton)e.Row.FindControl("btnEdit");
				HtmlInputButton htmlInputButton2 = (HtmlInputButton)e.Row.FindControl("btnView");
				CommonEnum.WXState wxstate = (CommonEnum.WXState)Enum.Parse(typeof(CommonEnum.WXState), DataBinder.Eval(e.Row.DataItem, "DeviceState").ToString());
				if (wxstate == CommonEnum.WXState.wait_approve)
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

		// Token: 0x040002B7 RID: 695
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002B8 RID: 696
		private WXZB.Model.ZB_MaintenanceInfo modelMaintenanceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x040002B9 RID: 697
		protected HtmlForm form1;

		// Token: 0x040002BA RID: 698
		protected Panel pnlSelect;

		// Token: 0x040002BB RID: 699
		protected DropDownList ddlType;

		// Token: 0x040002BC RID: 700
		protected TextBox txtName;

		// Token: 0x040002BD RID: 701
		protected Button btnSearch;

		// Token: 0x040002BE RID: 702
		protected GridView gvInfo;

		// Token: 0x040002BF RID: 703
		protected AspNetPager AspNetPager1;
	}
}
