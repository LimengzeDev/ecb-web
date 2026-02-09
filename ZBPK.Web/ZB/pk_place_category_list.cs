using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;
using ZBPK.BLL;
using ZBPK.Model;

namespace ZBPK.Web.ZB
{
	// Token: 0x02000014 RID: 20
	public class pk_place_category_list : AdminCommonJC
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00011320 File Offset: 0x0000F520
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00011344 File Offset: 0x0000F544
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "pk_place_category ";
			string showField = " *";
			string orderField = " Id";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000113B8 File Offset: 0x0000F5B8
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnID = '" + base.modelAreaUser.ColumnID + "'");
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and charindex('{0}',CategoryName)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00011434 File Offset: 0x0000F634
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_pkpc.Delete(id);
					this.bll_place.DeleteListByCategoryCode(this.model_pkpc.CategoryCode);
				}
			}
			this.Bind();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00011524 File Offset: 0x0000F724
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0001152E File Offset: 0x0000F72E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0400010D RID: 269
		private ZBPK.Model.pk_place_category model_pkpc = new ZBPK.Model.pk_place_category();

		// Token: 0x0400010E RID: 270
		private ZBPK.BLL.pk_place_category bll_pkpc = new ZBPK.BLL.pk_place_category();

		// Token: 0x0400010F RID: 271
		private ZBPK.BLL.pk_place bll_place = new ZBPK.BLL.pk_place();

		// Token: 0x04000110 RID: 272
		protected HtmlForm form1;

		// Token: 0x04000111 RID: 273
		protected Panel pnlPage;

		// Token: 0x04000112 RID: 274
		protected Panel Panel1;

		// Token: 0x04000113 RID: 275
		protected TextBox txtSearch;

		// Token: 0x04000114 RID: 276
		protected Button btnSearch;

		// Token: 0x04000115 RID: 277
		protected HtmlInputButton btnAdd;

		// Token: 0x04000116 RID: 278
		protected Button btnDel;

		// Token: 0x04000117 RID: 279
		protected GridView gvInfo;

		// Token: 0x04000118 RID: 280
		protected AspNetPager AspNetPager1;
	}
}
