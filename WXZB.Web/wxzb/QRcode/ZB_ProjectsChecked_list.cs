using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using WXZB.BLL;
using WXZB.Common;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x0200001A RID: 26
	public class ZB_ProjectsChecked_list : AdminCommonJC
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00009838 File Offset: 0x00007A38
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlDeliveryMethod, typeof(CommonEnum.DeliveryMethod));
				this.ddlDeliveryMethod.Items.Insert(0, new ListItem("==请选择==", ""));
				ZB_Funding_Sources zb_Funding_Sources = new ZB_Funding_Sources();
				DataTable dt = zb_Funding_Sources.GetList("ColumnId=" + base.modelAreaUser.ColumnID.ToString()).Tables[0];
				GetRecordByPageOrder.BindDropDownList(this.ddlFundingSource, dt, "", "DictText", "DictValue", "请选择", "");
				this.BindData();
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000098F8 File Offset: 0x00007AF8
		private void BindData()
		{
			string where = this.GetWhere();
			GetRecordByPageOrder.GetCount("ZB_Project a left join ZB_Funding_Sources b on a.FundingSourceId=b.DictValue and a.ColumnId=b.ColumnId", where, null);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("ZB_Project a left join ZB_Funding_Sources b on a.FundingSourceId=b.DictValue and a.ColumnId=b.ColumnId", where, null);
			this.gvProjects.DataSource = GetRecordByPageOrder.GetList("ZB_Project a left join ZB_Funding_Sources b on a.FundingSourceId=b.DictValue and a.ColumnId=b.ColumnId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.DictText FundingSource", where, "a.ApplyTime desc,a.BidDate desc,a.FundingSourceId,a.CheckTime desc", null);
			this.gvProjects.DataBind();
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00009978 File Offset: 0x00007B78
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.CheckStatus=" + 1.ToString() + " and a.ColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.ddlFundingSource.SelectedValue))
			{
				stringBuilder.Append(" and a.FundingSourceId=" + this.ddlFundingSource.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.ddlDeliveryMethod.SelectedValue))
			{
				stringBuilder.Append(" and a.DeliveryMethod=" + this.ddlDeliveryMethod.SelectedValue);
			}
			if (!string.IsNullOrEmpty(this.txtBegin.Text.Trim()))
			{
				stringBuilder.Append(" and a.BidDate>=CONVERT(datetime, '" + DateTime.Parse(this.txtBegin.Text.Trim()).ToString("yyyy-MM-dd 00:00:00") + "',120)");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" and a.BidDate<=CONVERT(datetime, '" + DateTime.Parse(this.txtEnd.Text.Trim()).ToString("yyyy-MM-dd 23:59:59") + "',120)");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.ProjectName like '{0}%' or a.ProjectNo like '{0}%')", DataSecurity.FilteSQLStr(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00009B10 File Offset: 0x00007D10
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00009B1A File Offset: 0x00007D1A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00009B24 File Offset: 0x00007D24
		protected void gvProjects_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = e.Row.FindControl("lblDeliveryMethod") as Label;
				string text = dataRowView["DeliveryMethod"].ToString();
				if (text != null)
				{
					if (!(text == "0"))
					{
						if (text == "1")
						{
							label.Text = "县级";
						}
					}
					else
					{
						label.Text = "学校";
					}
				}
			}
		}

		// Token: 0x04000100 RID: 256
		protected HtmlForm form1;

		// Token: 0x04000101 RID: 257
		protected Panel pnlButtons;

		// Token: 0x04000102 RID: 258
		protected Button btnOpen;

		// Token: 0x04000103 RID: 259
		protected Panel PnlJSearch;

		// Token: 0x04000104 RID: 260
		protected DropDownList ddlFundingSource;

		// Token: 0x04000105 RID: 261
		protected DropDownList ddlDeliveryMethod;

		// Token: 0x04000106 RID: 262
		protected TextBox txtBegin;

		// Token: 0x04000107 RID: 263
		protected TextBox txtEnd;

		// Token: 0x04000108 RID: 264
		protected TextBox txtKeywords;

		// Token: 0x04000109 RID: 265
		protected Button btnSearch;

		// Token: 0x0400010A RID: 266
		protected GridView gvProjects;

		// Token: 0x0400010B RID: 267
		protected Panel pnlPage;

		// Token: 0x0400010C RID: 268
		protected AspNetPager AspNetPager1;
	}
}
