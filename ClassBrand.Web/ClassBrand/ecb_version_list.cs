using System;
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
	// Token: 0x02000028 RID: 40
	public class ecb_version_list : Page
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x0000E12C File Offset: 0x0000C32C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000E150 File Offset: 0x0000C350
		private void Bind()
		{
			string where = this.GetWhere();
			string text = " ecb_Update ";
			string showField = " * ";
			string orderField = " VersionCode desc";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000E1C4 File Offset: 0x0000C3C4
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.txtSearch.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" AND UpdateContent like '%{0}%'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000E22B File Offset: 0x0000C42B
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000E235 File Offset: 0x0000C435
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000E240 File Offset: 0x0000C440
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					int versionCode = int.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_Update = this.bll_Update.GetModel(versionCode);
					if (this.model_Update != null)
					{
						if (this.bll_Update.Delete(versionCode))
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

		// Token: 0x040001BE RID: 446
		private ClassBrand.BLL.ecb_Update bll_Update = new ClassBrand.BLL.ecb_Update();

		// Token: 0x040001BF RID: 447
		private ClassBrand.Model.ecb_Update model_Update = new ClassBrand.Model.ecb_Update();

		// Token: 0x040001C0 RID: 448
		protected HtmlForm form1;

		// Token: 0x040001C1 RID: 449
		protected Panel pnlMb;

		// Token: 0x040001C2 RID: 450
		protected TextBox txtSearch;

		// Token: 0x040001C3 RID: 451
		protected Button btnSearch;

		// Token: 0x040001C4 RID: 452
		protected HtmlInputButton btnAdd;

		// Token: 0x040001C5 RID: 453
		protected Button btnDelete;

		// Token: 0x040001C6 RID: 454
		protected GridView gvData;

		// Token: 0x040001C7 RID: 455
		protected Panel pnlPage;

		// Token: 0x040001C8 RID: 456
		protected AspNetPager AspNetPager1;
	}
}
