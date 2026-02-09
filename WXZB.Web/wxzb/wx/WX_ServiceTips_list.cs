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
	// Token: 0x0200004F RID: 79
	public class WX_ServiceTips_list : AdminCommonJC
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x0001F5F0 File Offset: 0x0001D7F0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0001F61C File Offset: 0x0001D81C
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.dorpShowSize.Value);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" *");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder.ToString(), where, " RepairTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0001F6BC File Offset: 0x0001D8BC
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 and MaintenanceUser='" + base.UserId + "' and IsMaintenanceFinish=1");
			if (this.dropType.Value.Trim() != "" && this.dropType.Value.Trim() != "0")
			{
				if (this.txtSelect.Text.Trim() != "" && !string.IsNullOrEmpty(this.txtSelect.Text.Trim()))
				{
					if (this.dropType.Value.Trim() == "1")
					{
						stringBuilder.AppendFormat(" and charindex('{0}',RepairCode)>0 ", DataSecurity.FilteSQLStrAll(this.txtSelect.Text.Trim()));
					}
					if (this.dropType.Value.Trim() == "2")
					{
						string text = "";
						DataTable dataTable = this.bll_ZB_DeviceInfo.GetList(" DeviceName LIKE '" + this.txtSelect.Text.Trim() + "%'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (text == "")
								{
									object obj2 = text;
									text = string.Concat(new object[]
									{
										obj2,
										"'",
										dataRow["Id"],
										"'"
									});
								}
								else
								{
									object obj2 = text;
									text = string.Concat(new object[]
									{
										obj2,
										",'",
										dataRow["Id"],
										"'"
									});
								}
							}
							if (text != "")
							{
								stringBuilder.Append(" and DeviceId IN (" + text + ")");
							}
						}
						else
						{
							stringBuilder.Append(" and 1=2");
						}
					}
					if (this.dropType.Value.Trim() == "3")
					{
						string text2 = "";
						DataTable dataTable = new BM_Areas().GetList(" AreaName LIKE '" + this.txtSelect.Text.Trim() + "%'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								if (text2 == "")
								{
									object obj2 = text2;
									text2 = string.Concat(new object[]
									{
										obj2,
										"'",
										dataRow["ColumnID"],
										"'"
									});
								}
								else
								{
									object obj2 = text2;
									text2 = string.Concat(new object[]
									{
										obj2,
										",'",
										dataRow["ColumnID"],
										"'"
									});
								}
							}
							if (text2 != "")
							{
								stringBuilder.Append(" and ColumnID IN (" + text2 + ")");
							}
						}
						else
						{
							stringBuilder.Append(" and 1=2");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0001FB24 File Offset: 0x0001DD24
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0001FB2E File Offset: 0x0001DD2E
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0001FB38 File Offset: 0x0001DD38
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblDeviceName") as Label;
				Label label2 = e.Row.FindControl("lblSite") as Label;
				Label label3 = e.Row.FindControl("lblUnit") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modeldevice = this.bll_ZB_DeviceInfo.GetModel(new Guid(dataRowView["DeviceId"].ToString()));
				if (this.modeldevice != null)
				{
					label.Text = this.modeldevice.DeviceName;
					string siteNameByPath = this.bll_ZB_SiteInfo.GetSiteNameByPath(this.modeldevice.SitePath);
					label2.Text = siteNameByPath;
				}
				this.model_MaintenaceInfo = this.bllmainten.GetModel(new Guid(dataRowView["MaintenanceId"].ToString()));
				label3.Text = new BM_Areas().GetModel(Convert.ToInt32(this.model_MaintenaceInfo.ColumnId)).AreaName;
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0001FC70 File Offset: 0x0001DE70
		public string IsWrite(Guid MaintenanceId)
		{
			string result = "未填写";
			if (new WXZB.BLL.ZB_MaintainReview().Exists(" MaintainId='" + MaintenanceId + "' AND IsWrite=1"))
			{
				result = "已填写";
			}
			return result;
		}

		// Token: 0x04000431 RID: 1073
		private WXZB.BLL.ZB_DeviceInfo bll_ZB_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000432 RID: 1074
		private WXZB.BLL.ZB_SiteInfo bll_ZB_SiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000433 RID: 1075
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000434 RID: 1076
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000435 RID: 1077
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenaceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x04000436 RID: 1078
		protected HtmlForm form1;

		// Token: 0x04000437 RID: 1079
		protected Panel pnlSelect;

		// Token: 0x04000438 RID: 1080
		protected HtmlSelect dorpShowSize;

		// Token: 0x04000439 RID: 1081
		protected HtmlSelect dropType;

		// Token: 0x0400043A RID: 1082
		protected TextBox txtSelect;

		// Token: 0x0400043B RID: 1083
		protected Button btnSelect;

		// Token: 0x0400043C RID: 1084
		protected GridView gvInfo;

		// Token: 0x0400043D RID: 1085
		protected AspNetPager AspNetPager1;
	}
}
