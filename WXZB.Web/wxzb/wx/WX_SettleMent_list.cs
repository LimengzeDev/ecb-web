using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using WXZB.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000051 RID: 81
	public class WX_SettleMent_list : AdminCommonJC
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00020C2C File Offset: 0x0001EE2C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00020C6C File Offset: 0x0001EE6C
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.dorpShowSize.Value);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" *");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo a left join ZB_SettleMent b on a.MaintenanceId=b.MaintainId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder.ToString(), where, "case a.ApplyClearingState when 3 then 0 else 1 end,b.SettlementTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00020D0C File Offset: 0x0001EF0C
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" 1=1 ");
			stringBuilder.Append(string.Concat(new object[]
			{
				" and ApplyClearingState in (",
				Convert.ToInt32(CommonEnum.JSState.settled),
				",",
				Convert.ToInt32(CommonEnum.JSState.wait_settle),
				")"
			}));
			if (this.Area_Basic1.CurrentLevel >= 4)
			{
				stringBuilder.AppendFormat(" and charindex('{0}',ColumnId)>0 ", DataSecurity.FilteSQLStrAll(this.Area_Basic1.CurrentColumnId.ToString()));
			}
			if (this.dropState.Value.Trim() != "" && this.dropState.Value.Trim() != "0")
			{
				stringBuilder.AppendFormat(" and charindex('{0}',DeviceState)>0 ", DataSecurity.FilteSQLStrAll(this.dropState.Value.Trim()));
			}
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
						string text = "";
						DataTable dataTable = this.bll_ZB_DeviceInfo.GetList(" DeviceCode LIKE '" + this.txtSelect.Text.Trim() + "%'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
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
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00021274 File Offset: 0x0001F474
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00021280 File Offset: 0x0001F480
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblDeviceName") as Label;
				Label label2 = e.Row.FindControl("lblDeviceCode") as Label;
				Label label3 = e.Row.FindControl("lblSite") as Label;
				Label label4 = e.Row.FindControl("lblStatus") as Label;
				Label label5 = e.Row.FindControl("lblUnit") as Label;
				Label label6 = e.Row.FindControl("lblExamineTime") as Label;
				Label label7 = e.Row.FindControl("lblSettlementTime") as Label;
				LinkButton linkButton = e.Row.FindControl("btnSettle") as LinkButton;
				linkButton.Attributes.Add("href", "javascript:Audit('" + DataBinder.Eval(e.Row.DataItem, "MaintenanceId").ToString() + "')");
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modeldevice = this.bll_ZB_DeviceInfo.GetModel(new Guid(dataRowView["DeviceId"].ToString()));
				this.modeldevice = this.bll_ZB_DeviceInfo.GetModel(new Guid(dataRowView["DeviceId"].ToString()));
				LinkButton linkButton2 = e.Row.FindControl("lbtnShow") as LinkButton;
				if (this.modeldevice != null)
				{
					label.Text = this.modeldevice.DeviceName;
					label2.Text = this.modeldevice.DeviceCode;
					string siteNameByPath = this.bll_ZB_SiteInfo.GetSiteNameByPath(this.modeldevice.SitePath);
					label3.Text = siteNameByPath;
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
						label5.Text = new WXZB.BLL.ZB_Companiess().GetModel(this.modelCompany_MaitainInfo.CompaniessId).Name;
					}
					else
					{
						label5.Text = "未知企业";
					}
				}
				else if (this.model_MaintenaceInfo.MaintenanceType == 0)
				{
					label5.Text = new BM_Areas().GetModel(Convert.ToInt32(this.model_MaintenaceInfo.ColumnId)).AreaName;
				}
				string text = dataRowView["ApplyClearingState"].ToString();
				if (text != null)
				{
					if (!(text == "1"))
					{
						if (!(text == "2"))
						{
							if (!(text == "3"))
							{
								if (!(text == "4"))
								{
									if (text == "5")
									{
										label4.Text = "审核未通过";
										label4.Style.Add("color", "Red");
									}
								}
								else
								{
									label4.Text = "已结算";
								}
							}
							else
							{
								label4.Text = "待结算";
								linkButton.Visible = true;
								linkButton2.Visible = false;
							}
						}
						else
						{
							label4.Text = "待审核";
						}
					}
					else
					{
						label4.Text = "待申请";
					}
				}
				this.model_Settle = this.bllsettle.GetModelByMaintainId(new Guid(dataRowView["MaintenanceId"].ToString()));
				if (this.model_Settle != null)
				{
					label6.Text = string.Format("{0:f}", this.model_Settle.ExamineTime);
					label7.Text = string.Format("{0:f}", this.model_Settle.SettlementTime);
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x000216EC File Offset: 0x0001F8EC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000216F8 File Offset: 0x0001F8F8
		protected void lbtnShow_Command(object sender, CommandEventArgs e)
		{
			if (this.bllMaintenanceInfo.Exists(new Guid(e.CommandArgument.ToString())))
			{
				MessageBox.ResponseScript(this, string.Concat(new object[]
				{
					"top.topManager.openPage({ id: 'WX_Maintenance_view',href: '/wxzb/wx/WX_Maintenance_view.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&CtlId=lbtnShow&MenuId=",
					base.Request.QueryString["MenuId"],
					"&id=",
					e.CommandArgument,
					"',title: '费用详情'});"
				}));
			}
			else
			{
				MessageBox.Show(this, "操作失败，报单已不存在!");
			}
		}

		// Token: 0x04000474 RID: 1140
		private WXZB.BLL.ZB_DeviceInfo bll_ZB_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x04000475 RID: 1141
		private WXZB.BLL.ZB_SiteInfo bll_ZB_SiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000476 RID: 1142
		private WXZB.BLL.ZB_SettleMent bllsettle = new WXZB.BLL.ZB_SettleMent();

		// Token: 0x04000477 RID: 1143
		private WXZB.BLL.ZB_MaintenanceInfo bllmainten = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000478 RID: 1144
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x04000479 RID: 1145
		private WXZB.Model.ZB_MaintenanceInfo model_MaintenaceInfo = new WXZB.Model.ZB_MaintenanceInfo();

		// Token: 0x0400047A RID: 1146
		private WXZB.Model.ZB_SettleMent model_Settle = new WXZB.Model.ZB_SettleMent();

		// Token: 0x0400047B RID: 1147
		private WXZB.BLL.ZB_MaintainRecord bllMaintainRecord = new WXZB.BLL.ZB_MaintainRecord();

		// Token: 0x0400047C RID: 1148
		private WXZB.Model.ZB_MaintainRecord modelMaintainRecord = new WXZB.Model.ZB_MaintainRecord();

		// Token: 0x0400047D RID: 1149
		private WXZB.BLL.ZB_Company_MaintainInfo bllCompany_MaitainInfo = new WXZB.BLL.ZB_Company_MaintainInfo();

		// Token: 0x0400047E RID: 1150
		private WXZB.Model.ZB_Company_MaintainInfo modelCompany_MaitainInfo = new WXZB.Model.ZB_Company_MaintainInfo();

		// Token: 0x0400047F RID: 1151
		private WXZB.BLL.ZB_Companiess bll_Companiess = new WXZB.BLL.ZB_Companiess();

		// Token: 0x04000480 RID: 1152
		private WXZB.Model.ZB_Companiess model_Companiess = new WXZB.Model.ZB_Companiess();

		// Token: 0x04000481 RID: 1153
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x04000482 RID: 1154
		protected HtmlForm form1;

		// Token: 0x04000483 RID: 1155
		protected Panel pnlButtons;

		// Token: 0x04000484 RID: 1156
		protected Button btnOpen;

		// Token: 0x04000485 RID: 1157
		protected Panel pnlSelect;

		// Token: 0x04000486 RID: 1158
		protected HtmlSelect dorpShowSize;

		// Token: 0x04000487 RID: 1159
		protected Area_Basic Area_Basic1;

		// Token: 0x04000488 RID: 1160
		protected HtmlSelect dropState;

		// Token: 0x04000489 RID: 1161
		protected HtmlSelect dropType;

		// Token: 0x0400048A RID: 1162
		protected TextBox txtSelect;

		// Token: 0x0400048B RID: 1163
		protected Button btnSelect;

		// Token: 0x0400048C RID: 1164
		protected GridView gvInfo;

		// Token: 0x0400048D RID: 1165
		protected AspNetPager AspNetPager1;
	}
}
