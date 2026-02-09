using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000005 RID: 5
	public class ecb_classbrands_list : Page
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00003868 File Offset: 0x00001A68
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000388C File Offset: 0x00001A8C
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "dbo.ecb_classbrands a LEFT JOIN dbo.ecb_mode_config b  ON (a.Id=b.ClassBrandId) LEFT JOIN dbo.BM_Areas c ON (a.ColumnPath=c.ColumnPath) ";
			string showField = "a.Id,a.SeriaNo,Name,c.AreaName,(CASE WHEN Mode='1' THEN '考场模式' WHEN Mode='2' THEN '班牌模式' WHEN Mode='3' THEN '访客模式' ELSE '未设置班牌模式' END)AS ModeName";
			string orderField = " a.SeriaNo";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvData.DataBind();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003900 File Offset: 0x00001B00
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("a.ColumnPath='" + this._ac.modelAreaUser.ColumnPath + "'");
			if (this.txtSearch.Text.Trim() != "")
			{
				stringBuilder.AppendFormat(" AND a.SeriaNo = '{0}'", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003981 File Offset: 0x00001B81
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000398B File Offset: 0x00001B8B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003998 File Offset: 0x00001B98
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = Guid.Parse(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.model_classbrands = this.bll_classbrands.GetModel(guid);
					if (this.model_classbrands != null)
					{
						if (this.bll_classbrands.Delete(guid) && this.bll_mode.Delete(guid))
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
			this.Bind();
		}

		// Token: 0x04000017 RID: 23
		private ClassBrand.Model.ecb_classbrands model_classbrands = new ClassBrand.Model.ecb_classbrands();

		// Token: 0x04000018 RID: 24
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x04000019 RID: 25
		private ClassBrand.BLL.ecb_mode_config bll_mode = new ClassBrand.BLL.ecb_mode_config();

		// Token: 0x0400001A RID: 26
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400001B RID: 27
		protected HtmlForm form1;

		// Token: 0x0400001C RID: 28
		protected Panel PnlList1;

		// Token: 0x0400001D RID: 29
		protected Panel pnlAdminMB;

		// Token: 0x0400001E RID: 30
		protected Panel pnlMb;

		// Token: 0x0400001F RID: 31
		protected TextBox txtSearch;

		// Token: 0x04000020 RID: 32
		protected Button btnSearch;

		// Token: 0x04000021 RID: 33
		protected HtmlInputButton btnAdd;

		// Token: 0x04000022 RID: 34
		protected Button btnDelete;

		// Token: 0x04000023 RID: 35
		protected GridView gvData;

		// Token: 0x04000024 RID: 36
		protected Panel pnlPage;

		// Token: 0x04000025 RID: 37
		protected AspNetPager AspNetPager1;
	}
}
