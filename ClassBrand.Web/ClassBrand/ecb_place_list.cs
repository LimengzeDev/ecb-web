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
	// Token: 0x0200001E RID: 30
	public class ecb_place_list : Page
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.bindDrop();
				this.Bind();
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_place a LEFT JOIN dbo.ecb_place_category b ON (a.CategoryCode=b.CategoryCode) ";
			string showField = "Code,Name,ShortName,Location,CategoryName,MaxNum,b.CategoryCode";
			string orderField = " a.SortID DESC";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000BF4C File Offset: 0x0000A14C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.txtSearch.Text.Trim() != "")
			{
				if (this.ddlNameType.SelectedValue == "1")
				{
					stringBuilder.AppendFormat(" AND a.Name = '{0}'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
				}
				else if (this.ddlNameType.SelectedValue == "2")
				{
					stringBuilder.AppendFormat(" and a.ShortName='{0}'", this.txtSearch.Text.Trim().Trim());
				}
			}
			if (this.dropType.SelectedValue != "-1")
			{
				stringBuilder.AppendFormat(" and b.CategoryCode={0}", this.dropType.SelectedValue.Trim());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000C050 File Offset: 0x0000A250
		private void bindDrop()
		{
			DataTable dataSource = this.bll_place_category.GetAllList().Tables[0];
			this.dropType.DataSource = dataSource;
			this.dropType.DataValueField = "CategoryCode";
			this.dropType.DataTextField = "CategoryName";
			this.dropType.DataBind();
			this.dropType.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000C0D1 File Offset: 0x0000A2D1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000C0DB File Offset: 0x0000A2DB
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					string code = this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString();
					this.model_place = this.bll_place.GetModel(code);
					if (this.model_place != null)
					{
						if (this.bll_place.Delete(code))
						{
							MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
						}
					}
				}
			}
			MessageBox.ResponseScript(this, "layer.msg('删除成功')");
			this.Bind();
		}

		// Token: 0x04000154 RID: 340
		private ClassBrand.Model.ecb_place model_place = new ClassBrand.Model.ecb_place();

		// Token: 0x04000155 RID: 341
		private ClassBrand.BLL.ecb_place bll_place = new ClassBrand.BLL.ecb_place();

		// Token: 0x04000156 RID: 342
		private ClassBrand.Model.ecb_place_category model_place_category = new ClassBrand.Model.ecb_place_category();

		// Token: 0x04000157 RID: 343
		private ClassBrand.BLL.ecb_place_category bll_place_category = new ClassBrand.BLL.ecb_place_category();

		// Token: 0x04000158 RID: 344
		protected HtmlForm form1;

		// Token: 0x04000159 RID: 345
		protected Panel PnlList1;

		// Token: 0x0400015A RID: 346
		protected Panel pnlAdminMB;

		// Token: 0x0400015B RID: 347
		protected Panel pnlMb;

		// Token: 0x0400015C RID: 348
		protected DropDownList dropType;

		// Token: 0x0400015D RID: 349
		protected DropDownList ddlNameType;

		// Token: 0x0400015E RID: 350
		protected TextBox txtSearch;

		// Token: 0x0400015F RID: 351
		protected Button btnSearch;

		// Token: 0x04000160 RID: 352
		protected HtmlInputButton btnAdd;

		// Token: 0x04000161 RID: 353
		protected Button btnDelete;

		// Token: 0x04000162 RID: 354
		protected GridView gvData;

		// Token: 0x04000163 RID: 355
		protected Panel pnlPage;

		// Token: 0x04000164 RID: 356
		protected AspNetPager AspNetPager1;
	}
}
