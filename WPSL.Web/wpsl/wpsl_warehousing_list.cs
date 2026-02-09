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
	// Token: 0x02000038 RID: 56
	public class wpsl_warehousing_list : AdminCommonJC
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00020FB0 File Offset: 0x0001F1B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bindddl();
				this.Bind();
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00020FD8 File Offset: 0x0001F1D8
		private void Bindddl()
		{
			CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.StatusCode));
			this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(6.ToString()));
			this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(9.ToString()));
			this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(2.ToString()));
			this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(1.ToString()));
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000210A8 File Offset: 0x0001F2A8
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "wpsl_apply a left join aspnet_Membership c on a.Applier = c.UserId left join wpsl_flows d on a.FlowId = d.Id";
			string showField = "a.*,c.CName,d.TypeCode";
			string orderField = "ApplyTime desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0002111C File Offset: 0x0001F31C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnId = '" + base.modelAreaUser.ColumnID + "'");
			stringBuilder.AppendFormat(string.Concat(new string[]
			{
				" and TypeCode ='1' and (a.StatusCode =",
				3.ToString(),
				" or a.StatusCode =",
				4.ToString(),
				" or a.StatusCode =",
				5.ToString(),
				") "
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

		// Token: 0x0600018F RID: 399 RVA: 0x0002143C File Offset: 0x0001F63C
		protected void gvInfo_RowCommand(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblBeginTime");
				Label label2 = (Label)e.Row.FindControl("lblstatus");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnSend");
				this.model_apply = this.bll_apply.GetModel(dataRowView["ApplyNo"].ToString());
				if (this.model_apply != null)
				{
					if (!string.IsNullOrEmpty(this.model_apply.StatusCode))
					{
						label2.Text = CommonEnum.GetStatusCode(this.model_apply.StatusCode);
					}
					if (!string.IsNullOrEmpty(this.model_apply.ApplyTime.ToString()))
					{
						label.Text = string.Format("{0:yyyy-MM-dd}", this.model_apply.ApplyTime);
					}
					if (this.model_apply.StatusCode != Convert.ToString(3))
					{
						hyperLink.Visible = false;
					}
				}
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0002158E File Offset: 0x0001F78E
		protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00021598 File Offset: 0x0001F798
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000215A2 File Offset: 0x0001F7A2
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000273 RID: 627
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000274 RID: 628
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000275 RID: 629
		private WPSL.Model.wpsl_flow_checker model_checker = new WPSL.Model.wpsl_flow_checker();

		// Token: 0x04000276 RID: 630
		private WPSL.BLL.wpsl_flow_checker bll_checker = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000277 RID: 631
		protected HtmlForm form1;

		// Token: 0x04000278 RID: 632
		protected Panel PnlButtons;

		// Token: 0x04000279 RID: 633
		protected DropDownList ddlstyle;

		// Token: 0x0400027A RID: 634
		protected TextBox txtbox;

		// Token: 0x0400027B RID: 635
		protected Label Label1;

		// Token: 0x0400027C RID: 636
		protected DropDownList ddlStatus;

		// Token: 0x0400027D RID: 637
		protected Label Label2;

		// Token: 0x0400027E RID: 638
		protected TextBox txtStart;

		// Token: 0x0400027F RID: 639
		protected TextBox txtEnd;

		// Token: 0x04000280 RID: 640
		protected Button btnSearch;

		// Token: 0x04000281 RID: 641
		protected GridView gvInfo;

		// Token: 0x04000282 RID: 642
		protected AspNetPager AspNetPager1;
	}
}
