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
	// Token: 0x02000046 RID: 70
	public class OA_GongWen_Outer_PiBan : AdminCommonJC
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00026974 File Offset: 0x00024B74
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlStatus, typeof(CommonEnum.OuterNode));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(0.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(1.ToString()));
				this.ddlStatus.Items.Remove(this.ddlStatus.Items.FindByValue(2.ToString()));
				this.BindData();
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00026A24 File Offset: 0x00024C24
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

		// Token: 0x060001C9 RID: 457 RVA: 0x00026AB0 File Offset: 0x00024CB0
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
				stringBuilder.Append(" and a.Node>" + 2);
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

		// Token: 0x060001CA RID: 458 RVA: 0x00026C44 File Offset: 0x00024E44
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnPiBan");
				Label label = (Label)e.Row.FindControl("lblNode");
				string text = dataRowView["Node"].ToString();
				Guid gongwenId = new Guid(dataRowView["Id"].ToString());
				label.Text = CommonEnum.GetOuterNodeDescription(text);
				if (text == 3.ToString())
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.PiBan, new Guid(base.UserId));
					if (viewers != null && string.IsNullOrEmpty(viewers.FJZMark))
					{
						hyperLink.Visible = true;
					}
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00026D19 File Offset: 0x00024F19
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00026D21 File Offset: 0x00024F21
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000319 RID: 793
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400031A RID: 794
		protected HtmlForm form1;

		// Token: 0x0400031B RID: 795
		protected DropDownList ddlSize;

		// Token: 0x0400031C RID: 796
		protected DropDownList ddlStatus;

		// Token: 0x0400031D RID: 797
		protected TextBox txtStart;

		// Token: 0x0400031E RID: 798
		protected TextBox txtEnd;

		// Token: 0x0400031F RID: 799
		protected TextBox txtKeyword;

		// Token: 0x04000320 RID: 800
		protected Button btnSearch;

		// Token: 0x04000321 RID: 801
		protected GridView gvInfo;

		// Token: 0x04000322 RID: 802
		protected AspNetPager AspNetPager1;
	}
}
