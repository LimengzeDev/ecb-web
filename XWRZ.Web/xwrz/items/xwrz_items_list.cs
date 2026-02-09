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
	// Token: 0x02000009 RID: 9
	public class xwrz_items_list : AdminCommonJC
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000038B0 File Offset: 0x00001AB0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()) && !base.RoleLevel.Contains(2.ToString()) && !base.RoleLevel.Contains(3.ToString()) && !base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003910 File Offset: 0x00001B10
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "xwrz_items";
			string showField = "*";
			string orderField = " OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003984 File Offset: 0x00001B84
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			stringBuilder.AppendFormat("AND ColumnId = {0}", base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtSearch.Text))
			{
				stringBuilder.AppendFormat(" AND ( Id LIKE '%{0}%' OR  Description LIKE '%{0}%')", this.txtSearch.Text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000039EE File Offset: 0x00001BEE
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000039F6 File Offset: 0x00001BF6
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003A00 File Offset: 0x00001C00
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow && !string.IsNullOrEmpty(this.gvInfo.DataKeys[e.Row.RowIndex][0].ToString()))
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003A78 File Offset: 0x00001C78
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnDelete")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				int id = int.Parse(this.gvInfo.DataKeys[index][0].ToString());
				if (this.bll_records.GetList("ItemId = '" + id.ToString() + "'").Tables[0].Rows.Count > 0)
				{
					MessageBox.Show(this, "请先清空使用该配置的校务日志后再删除！");
					return;
				}
				if (this.bll_items.Delete(id))
				{
					this.Bind();
				}
			}
		}

		// Token: 0x04000039 RID: 57
		private XWRZ.BLL.xwrz_items bll_items = new XWRZ.BLL.xwrz_items();

		// Token: 0x0400003A RID: 58
		private XWRZ.Model.xwrz_items model_items = new XWRZ.Model.xwrz_items();

		// Token: 0x0400003B RID: 59
		private XWRZ.BLL.xwrz_records bll_records = new XWRZ.BLL.xwrz_records();

		// Token: 0x0400003C RID: 60
		protected HtmlForm form1;

		// Token: 0x0400003D RID: 61
		protected HtmlGenericControl container;

		// Token: 0x0400003E RID: 62
		protected Panel PnlAdminTop;

		// Token: 0x0400003F RID: 63
		protected TextBox txtSearch;

		// Token: 0x04000040 RID: 64
		protected Button btnSearch;

		// Token: 0x04000041 RID: 65
		protected GridView gvInfo;

		// Token: 0x04000042 RID: 66
		protected AspNetPager AspNetPager1;

		// Token: 0x04000043 RID: 67
		protected HtmlGenericControl div_btn;

		// Token: 0x04000044 RID: 68
		protected HiddenField hidIsAdmin;
	}
}
