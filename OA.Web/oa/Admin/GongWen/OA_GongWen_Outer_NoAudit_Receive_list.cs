using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x02000044 RID: 68
	public class OA_GongWen_Outer_NoAudit_Receive_list : AdminCommonJC
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0002619E File Offset: 0x0002439E
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000261B0 File Offset: 0x000243B0
		private void BindData()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_Outer_NoAudit a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0002623C File Offset: 0x0002443C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("a.Id in (SELECT GongWenId FROM dbo.OA_GongWen_Outer_NoAudit_View WHERE Viewer='{0}')", base.UserId);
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
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00026360 File Offset: 0x00024560
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00026368 File Offset: 0x00024568
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00026370 File Offset: 0x00024570
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnReceive");
				Label label = (Label)e.Row.FindControl("lblReceiptStatus");
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				OA.Model.OA_GongWen_Outer_NoAudit_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, new Guid(base.UserId));
				if (viewers.IsRead == 0)
				{
					hyperLink.Visible = true;
					label.Text = "未签收";
					return;
				}
				label.Text = "已签收";
			}
		}

		// Token: 0x040002FF RID: 767
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x04000300 RID: 768
		protected HtmlForm form1;

		// Token: 0x04000301 RID: 769
		protected DropDownList ddlSize;

		// Token: 0x04000302 RID: 770
		protected TextBox txtStart;

		// Token: 0x04000303 RID: 771
		protected TextBox txtEnd;

		// Token: 0x04000304 RID: 772
		protected TextBox txtKeyword;

		// Token: 0x04000305 RID: 773
		protected Button btnSearch;

		// Token: 0x04000306 RID: 774
		protected GridView gvInfo;

		// Token: 0x04000307 RID: 775
		protected AspNetPager AspNetPager1;
	}
}
