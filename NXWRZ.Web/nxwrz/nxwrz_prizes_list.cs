using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000019 RID: 25
	public class nxwrz_prizes_list : AdminCommonJC
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000100D4 File Offset: 0x0000E2D4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00010134 File Offset: 0x0000E334
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "nxwrz_prizes";
			string showField = "*";
			string orderField = " OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000101A8 File Offset: 0x0000E3A8
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			stringBuilder.AppendFormat("AND ColumnId = {0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" AND   name LIKE '%{0}%'", this.txtSearch.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00010212 File Offset: 0x0000E412
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0001021C File Offset: 0x0000E41C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && !string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00010294 File Offset: 0x0000E494
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				if (this.bll_prizes.Delete(new Guid(this.gvInfo.DataKeys[index][0].ToString())))
				{
					this.Bind();
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000102F3 File Offset: 0x0000E4F3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400010C RID: 268
		private NXWRZ.BLL.nxwrz_prizes bll_prizes = new NXWRZ.BLL.nxwrz_prizes();

		// Token: 0x0400010D RID: 269
		private NXWRZ.Model.nxwrz_prizes model_prizes = new NXWRZ.Model.nxwrz_prizes();

		// Token: 0x0400010E RID: 270
		protected HtmlForm form1;

		// Token: 0x0400010F RID: 271
		protected HtmlGenericControl container;

		// Token: 0x04000110 RID: 272
		protected Panel PnlAdminTop;

		// Token: 0x04000111 RID: 273
		protected TextBox txtSearch;

		// Token: 0x04000112 RID: 274
		protected Button btnSearch;

		// Token: 0x04000113 RID: 275
		protected GridView gvInfo;

		// Token: 0x04000114 RID: 276
		protected AspNetPager AspNetPager1;

		// Token: 0x04000115 RID: 277
		protected HiddenField hidIsAdmin;
	}
}
