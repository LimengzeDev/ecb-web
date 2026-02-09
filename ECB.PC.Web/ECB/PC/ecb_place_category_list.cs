using System;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000042 RID: 66
	public class ecb_place_category_list : Page
	{
		// Token: 0x06000192 RID: 402 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !base.IsPostBack;
			if (flag)
			{
				this.Bind();
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0001E120 File Offset: 0x0001C320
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

		// Token: 0x06000194 RID: 404 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			bool flag = !string.IsNullOrEmpty(this.txtSearch.Text.Trim());
			if (flag)
			{
				stringBuilder.AppendFormat(" and (charindex('{0}',CategoryName)>0 or charindex('{0}',CategoryCode)>0) ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0001E212 File Offset: 0x0001C412
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0001E21C File Offset: 0x0001C41C
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			bool flag = e.CommandName == "Del";
			if (flag)
			{
				GridViewRow gridViewRow = (GridViewRow)((LinkButton)e.CommandSource).Parent.Parent;
				Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex].Value.ToString());
				bool flag2 = this.bll.Delete(id);
				if (flag2)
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

		// Token: 0x06000197 RID: 407 RVA: 0x0001E2B8 File Offset: 0x0001C4B8
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			bool flag = e.Row.RowType == DataControlRowType.DataRow;
			if (flag)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model = this.bll.GetModel(new Guid(dataRowView["Id"].ToString()));
				bool flag2 = this.model != null;
				if (flag2)
				{
					LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
					linkButton.Attributes.Add("onclick", "javascript:return confirm('该操作不可恢复!是否确定删除！');");
				}
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0001E212 File Offset: 0x0001C412
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0001E212 File Offset: 0x0001C412
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400037F RID: 895
		private ECB.PC.Model.ecb_place_category model = new ECB.PC.Model.ecb_place_category();

		// Token: 0x04000380 RID: 896
		private ECB.PC.BLL.ecb_place_category bll = new ECB.PC.BLL.ecb_place_category();

		// Token: 0x04000381 RID: 897
		protected HtmlForm form1;

		// Token: 0x04000382 RID: 898
		protected Panel Panel1;

		// Token: 0x04000383 RID: 899
		protected Label lblPageSize;

		// Token: 0x04000384 RID: 900
		protected DropDownList ddlPageSize;

		// Token: 0x04000385 RID: 901
		protected TextBox txtSearch;

		// Token: 0x04000386 RID: 902
		protected Button btnSearch;

		// Token: 0x04000387 RID: 903
		protected HtmlInputButton btnAdd;

		// Token: 0x04000388 RID: 904
		protected GridView gvInfo;

		// Token: 0x04000389 RID: 905
		protected AspNetPager AspNetPager1;
	}
}
