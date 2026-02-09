using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace OA.Web.oa.Admin.GongWen
{
	// Token: 0x0200003B RID: 59
	public class OA_GongWen_Outer_ChengBan : AdminCommonJC
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0002286C File Offset: 0x00020A6C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.OuterNode));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(0.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(1.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(2.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(3.ToString()));
				this.BindData();
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00022944 File Offset: 0x00020B44
		private void BindData()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlSize.SelectedValue);
			string text = "OA_GongWen_Outer a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000229D0 File Offset: 0x00020BD0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" a.Id in (SELECT GongWenId FROM dbo.OA_GongWen_Outer_View WHERE Viewer='{0}')", base.UserId);
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and a.Node=" + this.ddlStatus.SelectedValue);
			}
			else
			{
				stringBuilder.Append(" and a.Node>" + 3);
			}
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
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00022B40 File Offset: 0x00020D40
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnBanLi");
				Label label = (Label)e.Row.FindControl("lblNode");
				string text = dataRowView["Node"].ToString();
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				label.Text = CommonEnum.GetOuterNodeDescription(text);
				if (text == 4.ToString())
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.ChengBan, new Guid(base.UserId));
					if (viewers != null && string.IsNullOrEmpty(viewers.Mark))
					{
						hyperLink.Visible = true;
					}
				}
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00022C15 File Offset: 0x00020E15
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00022C1D File Offset: 0x00020E1D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0400027F RID: 639
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000280 RID: 640
		protected HtmlForm form1;

		// Token: 0x04000281 RID: 641
		protected DropDownList ddlSize;

		// Token: 0x04000282 RID: 642
		protected DropDownList ddlStatus;

		// Token: 0x04000283 RID: 643
		protected TextBox txtStart;

		// Token: 0x04000284 RID: 644
		protected TextBox txtEnd;

		// Token: 0x04000285 RID: 645
		protected TextBox txtKeyword;

		// Token: 0x04000286 RID: 646
		protected Button btnSearch;

		// Token: 0x04000287 RID: 647
		protected GridView gvInfo;

		// Token: 0x04000288 RID: 648
		protected AspNetPager AspNetPager1;
	}
}
