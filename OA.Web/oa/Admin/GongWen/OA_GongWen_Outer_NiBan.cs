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
	// Token: 0x0200003E RID: 62
	public class OA_GongWen_Outer_NiBan : AdminCommonJC
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00023930 File Offset: 0x00021B30
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.OuterNode));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(0.ToString()));
				this.BindData();
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0002398C File Offset: 0x00021B8C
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

		// Token: 0x06000191 RID: 401 RVA: 0x00023A18 File Offset: 0x00021C18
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
				stringBuilder.Append(" and a.Node>" + 0);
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

		// Token: 0x06000192 RID: 402 RVA: 0x00023BAC File Offset: 0x00021DAC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnNiBan");
				Label label = (Label)e.Row.FindControl("lblNode");
				string text = dataRowView["Node"].ToString();
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				label.Text = CommonEnum.GetOuterNodeDescription(text);
				if (text == 1.ToString())
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.NiBan, new Guid(base.UserId));
					if (viewers != null && string.IsNullOrEmpty(viewers.Mark))
					{
						hyperLink.Visible = true;
					}
				}
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00023C81 File Offset: 0x00021E81
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00023C89 File Offset: 0x00021E89
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x040002AD RID: 685
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x040002AE RID: 686
		protected HtmlForm form1;

		// Token: 0x040002AF RID: 687
		protected DropDownList ddlSize;

		// Token: 0x040002B0 RID: 688
		protected DropDownList ddlStatus;

		// Token: 0x040002B1 RID: 689
		protected TextBox txtStart;

		// Token: 0x040002B2 RID: 690
		protected TextBox txtEnd;

		// Token: 0x040002B3 RID: 691
		protected TextBox txtKeyword;

		// Token: 0x040002B4 RID: 692
		protected Button btnSearch;

		// Token: 0x040002B5 RID: 693
		protected GridView gvInfo;

		// Token: 0x040002B6 RID: 694
		protected AspNetPager AspNetPager1;
	}
}
