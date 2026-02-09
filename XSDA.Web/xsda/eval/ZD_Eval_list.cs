using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSDA.BLL;
using XSDA.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XSDA.Web.xsda.eval
{
	// Token: 0x0200002B RID: 43
	public class ZD_Eval_list : AdminCommonJC
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00012DE4 File Offset: 0x00010FE4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.BindData();
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00012E0C File Offset: 0x0001100C
		private void BindData()
		{
			string where = this.GetWhere();
			string text = "DA_ZD_Eval";
			string showField = "*";
			string orderField = "OrderId";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00012E7C File Offset: 0x0001107C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SchoolColumnId=" + this.Area_Basic1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.Append(" and Name like '%" + DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()) + "%'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00012EF8 File Offset: 0x000110F8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00012F00 File Offset: 0x00011100
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00012F08 File Offset: 0x00011108
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.model_zd_eval = this.bll_zd_eval.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.model_zd_eval != null)
					{
						this.bll_zd_eval.Delete(this.model_zd_eval.ID);
					}
				}
			}
			this.BindData();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00012FDC File Offset: 0x000111DC
		protected void btnSort_Click(object sender, EventArgs e)
		{
			int value = 0;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				this.model_zd_eval = this.bll_zd_eval.GetModel((Guid)this.gvInfo.DataKeys[gridViewRow.RowIndex][0]);
				if (this.model_zd_eval != null)
				{
					TextBox textBox = (TextBox)gridViewRow.FindControl("txtOrder");
					if (int.TryParse(textBox.Text, out value))
					{
						this.model_zd_eval.OrderId = new int?(value);
						this.bll_zd_eval.Update(this.model_zd_eval);
					}
				}
			}
			this.BindData();
		}

		// Token: 0x0400022D RID: 557
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400022E RID: 558
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400022F RID: 559
		private XSDA.BLL.DA_ZD_Eval bll_zd_eval = new XSDA.BLL.DA_ZD_Eval();

		// Token: 0x04000230 RID: 560
		private XSDA.Model.DA_ZD_Eval model_zd_eval = new XSDA.Model.DA_ZD_Eval();

		// Token: 0x04000231 RID: 561
		protected HtmlForm form1;

		// Token: 0x04000232 RID: 562
		protected Panel PnlAdminTop;

		// Token: 0x04000233 RID: 563
		protected Area_Basic Area_Basic1;

		// Token: 0x04000234 RID: 564
		protected TextBox txtKeywords;

		// Token: 0x04000235 RID: 565
		protected Button btnSearch;

		// Token: 0x04000236 RID: 566
		protected CustomValidator CustomValidator1;

		// Token: 0x04000237 RID: 567
		protected GridView gvInfo;

		// Token: 0x04000238 RID: 568
		protected Panel pnlButtons;

		// Token: 0x04000239 RID: 569
		protected AspNetPager AspNetPager1;

		// Token: 0x0400023A RID: 570
		protected CheckBox chkAll1;

		// Token: 0x0400023B RID: 571
		protected Button btnDel;

		// Token: 0x0400023C RID: 572
		protected HtmlInputButton btnAdd;

		// Token: 0x0400023D RID: 573
		protected Button btnSort;
	}
}
