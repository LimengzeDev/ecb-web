using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x02000030 RID: 48
	public class config_score_list : AdminCommonJC
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00014828 File Offset: 0x00012A28
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()))
			{
				base.RoleLevel.Contains(3.ToString());
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0001489C File Offset: 0x00012A9C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "DA_Config_Score a left join BM_Areas b on a.SchoolColumnId=b.ColumnID";
			string showField = "b.AreaName,a.*";
			string orderField = "SchoolColumnId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0001490C File Offset: 0x00012B0C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				stringBuilder.Append(" and SchoolColumnId=" + this.Area_Basic1.CurrentColumnId);
			}
			else
			{
				stringBuilder.AppendFormat(" and (a.SchoolColumnPath='{0}' OR a.SchoolColumnPath like '{0}|%')", this.Area_Basic1.CurrentColumnPath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00014981 File Offset: 0x00012B81
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00014989 File Offset: 0x00012B89
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00014994 File Offset: 0x00012B94
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Panel panel = e.Row.FindControl("pnlEdit") as Panel;
				if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
				{
					panel.Visible = false;
				}
			}
		}

		// Token: 0x0400028A RID: 650
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400028B RID: 651
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400028C RID: 652
		protected HtmlForm form1;

		// Token: 0x0400028D RID: 653
		protected Panel PnlAdminTop;

		// Token: 0x0400028E RID: 654
		protected Area_Basic Area_Basic1;

		// Token: 0x0400028F RID: 655
		protected TextBox txtKeywords;

		// Token: 0x04000290 RID: 656
		protected Button btnSearch;

		// Token: 0x04000291 RID: 657
		protected GridView gvInfo;

		// Token: 0x04000292 RID: 658
		protected Panel pnlButtons;

		// Token: 0x04000293 RID: 659
		protected AspNetPager AspNetPager1;

		// Token: 0x04000294 RID: 660
		protected HtmlInputButton btnAdd;
	}
}
