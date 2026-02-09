using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace XWRZ.Web.xwrz.items
{
	// Token: 0x0200000B RID: 11
	public class xwrz_prizes_list : AdminCommonJC
	{
		// Token: 0x06000031 RID: 49 RVA: 0x00003F58 File Offset: 0x00002158
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003FB8 File Offset: 0x000021B8
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "xwrz_prizes";
			string showField = "*";
			string orderField = " OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000402C File Offset: 0x0000222C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			stringBuilder.AppendFormat("AND ColumnId = {0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" AND ( Id LIKE '%{0}%' OR  name LIKE '%{0}%')", this.txtSearch.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004096 File Offset: 0x00002296
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000040A0 File Offset: 0x000022A0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && !string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
			{
				this.model_prizes = this.bll_prizes.GetModel(int.Parse(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()));
				Label label = (Label)e.Row.FindControl("lblCategory");
				if (this.model_prizes.Category == "1")
				{
					label.Text = "周";
				}
				if (this.model_prizes.Category == "2")
				{
					label.Text = "日";
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000041B4 File Offset: 0x000023B4
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				int id = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
				if (this.bll_awardsRecords.GetList("PrizeId = '" + id.ToString() + "'").Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "请先清空使用该配置的获奖记录后再删除！");
					return;
				}
				if (this.bll_prizes.Delete(id))
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000425D File Offset: 0x0000245D
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000051 RID: 81
		private XWRZ.BLL.xwrz_prizes bll_prizes = new XWRZ.BLL.xwrz_prizes();

		// Token: 0x04000052 RID: 82
		private XWRZ.Model.xwrz_prizes model_prizes = new XWRZ.Model.xwrz_prizes();

		// Token: 0x04000053 RID: 83
		private XWRZ.BLL.xwrz_awards_records bll_awardsRecords = new XWRZ.BLL.xwrz_awards_records();

		// Token: 0x04000054 RID: 84
		protected HtmlForm form1;

		// Token: 0x04000055 RID: 85
		protected HtmlGenericControl container;

		// Token: 0x04000056 RID: 86
		protected Panel PnlAdminTop;

		// Token: 0x04000057 RID: 87
		protected TextBox txtSearch;

		// Token: 0x04000058 RID: 88
		protected Button btnSearch;

		// Token: 0x04000059 RID: 89
		protected GridView gvInfo;

		// Token: 0x0400005A RID: 90
		protected AspNetPager AspNetPager1;

		// Token: 0x0400005B RID: 91
		protected HtmlGenericControl div_btn;

		// Token: 0x0400005C RID: 92
		protected HiddenField hidIsAdmin;
	}
}
