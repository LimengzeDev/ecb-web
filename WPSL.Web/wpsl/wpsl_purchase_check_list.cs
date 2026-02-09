using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000034 RID: 52
	public class wpsl_purchase_check_list : AdminCommonJC
	{
		// Token: 0x06000170 RID: 368 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.purchase_StatusCode));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(5.ToString()));
				this.BindData();
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0001E24C File Offset: 0x0001C44C
		private void BindData()
		{
			string text = "wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail d on a.FlowId=d.FlowId AND a.FlowCode=d.FlowCode LEFT JOIN dbo.aspnet_Membership e ON a.Creator=e.UserId AND a.ColumnId=e.ColumnID";
			string showField = "a.*,d.FlowName,e.CName CreatorName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new object[]
			{
				" a.ColumnId=",
				base.modelAreaUser.ColumnID,
				" and a.StatusCode<>",
				5.ToString()
			}));
			stringBuilder.Append(string.Concat(new string[]
			{
				" and (EXISTS(SELECT * FROM wpsl_flow_checker b WHERE b.FlowId=a.FlowId AND b.FlowCode=a.FlowCode AND b.CheckUserId='",
				base.UserId,
				"') OR EXISTS (SELECT * FROM dbo.wpsl_check_records c WHERE c.MapNo=a.PurchaseNo AND c.ColumnId=a.ColumnId AND c.Checker='",
				base.UserId,
				"'))"
			}));
			if (!string.IsNullOrEmpty(this.txtStart.Text.Trim()))
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue))
				{
					stringBuilder.Append(" and a.CreateTime>=cast('" + minValue.AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2))
				{
					stringBuilder.Append(" and a.CreateTime<=cast('" + minValue2.ToString("yyyy-MM-dd 23:59:59") + "' as DateTime)");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlStatus.SelectedValue))
			{
				stringBuilder.Append(" and a.StatusCode=" + this.ddlStatus.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtPurchaseNo.Text.Trim()))
			{
				stringBuilder.Append(" and a.PurchaseNo='" + DataSecurity.FilteSQLStrAll(this.txtPurchaseNo.Text.Trim()) + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0001E4C9 File Offset: 0x0001C6C9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblStatus");
				Label label2 = (Label)e.Row.FindControl("lblFlow");
				Label label3 = (Label)e.Row.FindControl("lblFlowChecker");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnCheck");
				string text = dataRowView["StatusCode"].ToString();
				label.Text = CommonEnum.GetPurchaseStatus(text);
				if (text != 1.ToString())
				{
					label2.Text = "";
					hyperLink.Visible = false;
				}
				else if (!this.bll_checker.ExistsbyFlowIdCode(new Guid(dataRowView["FlowId"].ToString()), dataRowView["FlowCode"].ToString(), new Guid(base.UserId)))
				{
					hyperLink.Visible = false;
				}
				if (dataRowView["StatusCode"].ToString() == 0.ToString() || dataRowView["StatusCode"].ToString() == 4.ToString() || dataRowView["StatusCode"].ToString() == 3.ToString() || dataRowView["StatusCode"].ToString() == 2.ToString())
				{
					DataSet list = this.bll_check_records.GetList(1, string.Concat(new object[]
					{
						"ColumnId=",
						base.modelAreaUser.ColumnID,
						" AND MapNo ='",
						dataRowView["PurchaseNo"].ToString(),
						"' AND FlowId='",
						dataRowView["FlowId"],
						"' AND FlowCode='",
						dataRowView["FlowCode"],
						"'"
					}), "CheckTime desc");
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						string cname = this.bll_users.GetCName(new Guid(list.Tables[0].Rows[0]["Checker"].ToString()));
						label3.Attributes["title"] = cname;
						label3.Text = cname;
					}
				}
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0001E7C4 File Offset: 0x0001C9C4
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000221 RID: 545
		private wpsl_flow_checker bll_checker = new wpsl_flow_checker();

		// Token: 0x04000222 RID: 546
		private wpsl_flow_checker bll_flow_checker = new wpsl_flow_checker();

		// Token: 0x04000223 RID: 547
		private aspnet_Users bll_users = new aspnet_Users();

		// Token: 0x04000224 RID: 548
		private wpsl_check_records bll_check_records = new wpsl_check_records();

		// Token: 0x04000225 RID: 549
		protected HtmlForm form1;

		// Token: 0x04000226 RID: 550
		protected Panel PnlButtons;

		// Token: 0x04000227 RID: 551
		protected DropDownList ddlStatus;

		// Token: 0x04000228 RID: 552
		protected TextBox txtStart;

		// Token: 0x04000229 RID: 553
		protected TextBox txtEnd;

		// Token: 0x0400022A RID: 554
		protected TextBox txtPurchaseNo;

		// Token: 0x0400022B RID: 555
		protected Button btnSearch;

		// Token: 0x0400022C RID: 556
		protected GridView gvInfo;

		// Token: 0x0400022D RID: 557
		protected AspNetPager AspNetPager1;
	}
}
