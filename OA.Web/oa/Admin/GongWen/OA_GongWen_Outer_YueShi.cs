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
	// Token: 0x02000049 RID: 73
	public class OA_GongWen_Outer_YueShi : AdminCommonJC
	{
		// Token: 0x060001DB RID: 475 RVA: 0x00028208 File Offset: 0x00026408
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.OuterNode));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(0.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(1.ToString()));
				this.BindData();
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0002828C File Offset: 0x0002648C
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

		// Token: 0x060001DD RID: 477 RVA: 0x00028318 File Offset: 0x00026518
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" a.ColumnId=" + base.modelAreaUser.ColumnID);
			stringBuilder.AppendFormat(" and a.Id in (SELECT GongWenId FROM dbo.OA_GongWen_Outer_View WHERE Viewer='{0}')", base.UserId);
			if (this.ddlStatus.SelectedValue != "-1")
			{
				stringBuilder.Append(" and a.Node=" + this.ddlStatus.SelectedValue);
			}
			else
			{
				stringBuilder.Append(" and a.Node>" + 1);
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

		// Token: 0x060001DE RID: 478 RVA: 0x000284AC File Offset: 0x000266AC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnYueShi");
				Label label = (Label)e.Row.FindControl("lblNode");
				string text = dataRowView["Node"].ToString();
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				label.Text = CommonEnum.GetOuterNodeDescription(text);
				if (text == 2.ToString())
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.YueShi, new Guid(base.UserId));
					if (viewers != null && string.IsNullOrEmpty(viewers.JZMark))
					{
						hyperLink.Visible = true;
					}
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00028581 File Offset: 0x00026781
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00028589 File Offset: 0x00026789
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0400034C RID: 844
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400034D RID: 845
		protected HtmlForm form1;

		// Token: 0x0400034E RID: 846
		protected DropDownList ddlSize;

		// Token: 0x0400034F RID: 847
		protected DropDownList ddlStatus;

		// Token: 0x04000350 RID: 848
		protected TextBox txtStart;

		// Token: 0x04000351 RID: 849
		protected TextBox txtEnd;

		// Token: 0x04000352 RID: 850
		protected TextBox txtKeyword;

		// Token: 0x04000353 RID: 851
		protected Button btnSearch;

		// Token: 0x04000354 RID: 852
		protected GridView gvInfo;

		// Token: 0x04000355 RID: 853
		protected AspNetPager AspNetPager1;
	}
}
