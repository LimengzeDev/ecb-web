using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x0200003A RID: 58
	public class WX_Declare_list : AdminCommonJC
	{
		// Token: 0x06000145 RID: 325 RVA: 0x00016854 File Offset: 0x00014A54
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00016894 File Offset: 0x00014A94
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.dorpShowSize.Value);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" *");
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_MaintenanceInfo", where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("ZB_MaintenanceInfo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder.ToString(), where, "case ZB_MaintenanceInfo.ApplyClearingState when 2 then 0 when 5 then 1 else ApplyClearingState end,ResponseTime desc", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00016934 File Offset: 0x00014B34
		protected string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ApplyClearingState IS NOT NULL AND ApplyClearingState!=" + 1);
			if (this.Area_Basic1.CurrentLevel >= 4)
			{
				stringBuilder.AppendFormat(" and ColumnId= {0}", DataSecurity.FilteSQLStrAll(this.Area_Basic1.CurrentColumnId.ToString()));
				stringBuilder.Append(" and MaintenanceType in(1,2)");
			}
			else if (this.Area_Basic1.CurrentLevel < 4)
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" AND (ColumnPath LIKE '",
					base.modelAreaUser.ColumnPath,
					"|%' and MaintenanceType in (1,2)) or (ColumnId=",
					base.modelAreaUser.ColumnID,
					")"
				}));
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

		// Token: 0x06000148 RID: 328 RVA: 0x00016EE0 File Offset: 0x000150E0
		protected void btnSelect_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00016EEA File Offset: 0x000150EA
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00016EF4 File Offset: 0x000150F4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblDeviceName") as Label;
				Label label2 = e.Row.FindControl("lblDeviceCode") as Label;
				Label label3 = e.Row.FindControl("lblSite") as Label;
				Label label4 = e.Row.FindControl("lblStatus") as Label;
				Panel panel = e.Row.FindControl("pnlAudit") as Panel;
				LinkButton linkButton = e.Row.FindControl("lbtnShow") as LinkButton;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.modeldevice = this.bll_ZB_DeviceInfo.GetModel(new Guid(dataRowView["DeviceId"].ToString()));
				if (this.modeldevice != null)
				{
					label.Text = this.modeldevice.DeviceName;
					label2.Text = this.modeldevice.DeviceCode;
					string siteNameByPath = this.bll_ZB_SiteInfo.GetSiteNameByPath(this.modeldevice.SitePath);
					label3.Text = siteNameByPath;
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
							}
						}
						else
						{
							label4.Text = "待审核";
							panel.Style.Add("display", "inline");
							linkButton.Visible = false;
						}
					}
					else
					{
						label4.Text = "待申请";
					}
				}
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00017114 File Offset: 0x00015314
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

		// Token: 0x040002EC RID: 748
		private WXZB.BLL.ZB_DeviceInfo bll_ZB_DeviceInfo = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040002ED RID: 749
		private WXZB.BLL.ZB_SiteInfo bll_ZB_SiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x040002EE RID: 750
		private WXZB.Model.ZB_DeviceInfo modeldevice = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040002EF RID: 751
		private WXZB.BLL.ZB_MaintenanceInfo bllMaintenanceInfo = new WXZB.BLL.ZB_MaintenanceInfo();

		// Token: 0x040002F0 RID: 752
		protected HtmlForm form1;

		// Token: 0x040002F1 RID: 753
		protected Panel pnlButtons;

		// Token: 0x040002F2 RID: 754
		protected Button btnOpen;

		// Token: 0x040002F3 RID: 755
		protected Panel pnlSelect;

		// Token: 0x040002F4 RID: 756
		protected HtmlSelect dorpShowSize;

		// Token: 0x040002F5 RID: 757
		protected Area_Basic Area_Basic1;

		// Token: 0x040002F6 RID: 758
		protected HtmlSelect dropState;

		// Token: 0x040002F7 RID: 759
		protected HtmlSelect dropType;

		// Token: 0x040002F8 RID: 760
		protected TextBox txtSelect;

		// Token: 0x040002F9 RID: 761
		protected Button btnSelect;

		// Token: 0x040002FA RID: 762
		protected GridView gvInfo;

		// Token: 0x040002FB RID: 763
		protected AspNetPager AspNetPager1;
	}
}
