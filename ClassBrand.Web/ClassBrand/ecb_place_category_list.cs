using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200001B RID: 27
	public class ecb_place_category_list : Page
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000B56C File Offset: 0x0000976C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000B590 File Offset: 0x00009790
		public void Bind()
		{
			this.AspNetPager1.PageSize = Convert.ToInt32(this.ddlPageSize.SelectedValue);
			string where = this.GetWhere();
			string text = "ecb_place_category  ";
			string showField = " *";
			string orderField = " SortID";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000B620 File Offset: 0x00009820
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',CategoryName)>0 or charindex('{0}',CategoryCode)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000B67F File Offset: 0x0000987F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000B68C File Offset: 0x0000988C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				if (this.bll.Delete(id))
				{
					MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
					this.Bind();
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000B730 File Offset: 0x00009930
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model = this.bll.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model != null)
				{
					LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
					linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定删除！');");
				}
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000B7C7 File Offset: 0x000099C7
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000B7D1 File Offset: 0x000099D1
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000130 RID: 304
		private ClassBrand.Model.ecb_place_category model = new ClassBrand.Model.ecb_place_category();

		// Token: 0x04000131 RID: 305
		private ClassBrand.BLL.ecb_place_category bll = new ClassBrand.BLL.ecb_place_category();

		// Token: 0x04000132 RID: 306
		protected HtmlForm form1;

		// Token: 0x04000133 RID: 307
		protected Panel Panel1;

		// Token: 0x04000134 RID: 308
		protected Label lblPageSize;

		// Token: 0x04000135 RID: 309
		protected DropDownList ddlPageSize;

		// Token: 0x04000136 RID: 310
		protected TextBox txtSearch;

		// Token: 0x04000137 RID: 311
		protected Button btnSearch;

		// Token: 0x04000138 RID: 312
		protected HtmlInputButton btnAdd;

		// Token: 0x04000139 RID: 313
		protected GridView gvInfo;

		// Token: 0x0400013A RID: 314
		protected AspNetPager AspNetPager1;
	}
}
