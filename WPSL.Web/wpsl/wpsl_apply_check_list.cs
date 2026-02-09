using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using WPSL.Common;
using WPSL.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000015 RID: 21
	public class wpsl_apply_check_list : AdminCommonJC
	{
		// Token: 0x0600009F RID: 159 RVA: 0x0000FD68 File Offset: 0x0000DF68
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bindddl();
				this.Bind();
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000FD90 File Offset: 0x0000DF90
		private void Bindddl()
		{
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
			this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(6.ToString()));
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "wpsl_apply a left join wpsl_flow_detail b on a.FlowCode = b.FlowCode and a.FlowId = b.FlowId left join aspnet_Membership c on a.Applier = c.UserId";
			string showField = "a.*,b.FlowName,c.CName";
			string orderField = "ApplyTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000FE54 File Offset: 0x0000E054
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID='" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.AppendFormat(string.Concat(new object[]
			{
				" and a.StatusCode<>",
				6.ToString(),
				"  and (exists(select * from wpsl_flow_checker  where FlowCode = a.FlowCode  and FlowId  =a.FlowId and  ColumnID='",
				base.modelAreaUser.ColumnID,
				"'  and CheckUserId = '",
				base.UserId,
				"') or exists( select * from wpsl_check_records where  FlowId  =a.FlowId and ColumnID='",
				base.modelAreaUser.ColumnID,
				"'  and Checker  = '",
				base.UserId,
				"' ))"
			}), new object[0]);
			if (this.ddlstyle.SelectedValue == "1")
			{
				if (!string.IsNullOrEmpty(this.txtbox.Text.Trim()))
				{
					stringBuilder.AppendFormat(" and charindex('{0}',CName)>0 ", DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
				}
			}
			if (this.ddlstyle.SelectedValue == "2")
			{
				if (!string.IsNullOrEmpty(this.txtbox.Text.Trim()))
				{
					stringBuilder.AppendFormat(" and charindex('{0}',ApplyNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
				}
			}
			if (this.ddlstyle.SelectedValue == "3")
			{
				if (!string.IsNullOrEmpty(this.txtbox.Text.Trim()))
				{
					stringBuilder.AppendFormat(" and charindex('{0}',Title)>0 ", DataSecurity.FilteSQLStrAll(this.txtbox.Text.Trim()));
				}
			}
			if (this.ddlStatus.SelectedValue != "")
			{
				stringBuilder.Append(" and StatusCode ='" + this.ddlStatus.SelectedValue + "'");
			}
			if (this.txtStart.Text != "")
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParse(this.txtStart.Text.Trim(), out minValue) || minValue < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and '" + minValue + "'  < ApplyTime   ");
				}
			}
			if (this.txtEnd.Text != "")
			{
				DateTime minValue2 = DateTime.MinValue;
				if (DateTime.TryParse(this.txtEnd.Text.Trim(), out minValue2) || minValue2 < DateTime.Now.AddDays(1.0))
				{
					stringBuilder.Append(" and ApplyTime < '" + minValue2.AddDays(1.0) + "' ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000101A8 File Offset: 0x0000E3A8
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblBeginTime");
				Label label2 = (Label)e.Row.FindControl("lblstatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnCheck");
				Label label3 = (Label)e.Row.FindControl("lblSection");
				this.model_apply = this.bll_apply.GetModel(dataRowView["ApplyNo"].ToString());
				if (this.model_apply != null)
				{
					if (!string.IsNullOrEmpty(this.model_apply.StatusCode))
					{
						label2.Text = CommonEnum.GetStatusCode(this.model_apply.StatusCode);
					}
					if (!string.IsNullOrEmpty(this.model_apply.ApplyTime.ToString()))
					{
						label.Text = string.Format("{0:yyyy-MM-dd HH:mm}", this.model_apply.ApplyTime);
					}
					if (this.model_apply.StatusCode != Convert.ToString(1))
					{
						label3.Text = "";
						hyperLink.Visible = false;
					}
					else if (!this.bll_checker.ExistsbyFlowIdCode(this.model_apply.FlowId, this.model_apply.FlowCode, new Guid(base.UserId)))
					{
						hyperLink.Visible = false;
					}
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0001035E File Offset: 0x0000E55E
		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00010368 File Offset: 0x0000E568
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00010372 File Offset: 0x0000E572
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000080 RID: 128
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000081 RID: 129
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000082 RID: 130
		private WPSL.Model.wpsl_flow_checker model_checker = new WPSL.Model.wpsl_flow_checker();

		// Token: 0x04000083 RID: 131
		private WPSL.BLL.wpsl_flow_checker bll_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000084 RID: 132
		protected HtmlForm form1;

		// Token: 0x04000085 RID: 133
		protected Panel PnlButtons;

		// Token: 0x04000086 RID: 134
		protected DropDownList ddlstyle;

		// Token: 0x04000087 RID: 135
		protected TextBox txtbox;

		// Token: 0x04000088 RID: 136
		protected Label Label1;

		// Token: 0x04000089 RID: 137
		protected DropDownList ddlStatus;

		// Token: 0x0400008A RID: 138
		protected Label Label2;

		// Token: 0x0400008B RID: 139
		protected TextBox txtStart;

		// Token: 0x0400008C RID: 140
		protected TextBox txtEnd;

		// Token: 0x0400008D RID: 141
		protected Button btnSearch;

		// Token: 0x0400008E RID: 142
		protected GridView gvInfo;

		// Token: 0x0400008F RID: 143
		protected AspNetPager AspNetPager1;
	}
}
