using System;
using System.Linq;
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
	// Token: 0x02000026 RID: 38
	public class config_scoreGrade_list : AdminCommonJC
	{
		// Token: 0x0600010F RID: 271 RVA: 0x00012383 File Offset: 0x00010583
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000123AC File Offset: 0x000105AC
		private void Bind()
		{
			string where = this.GetWhere();
			string text = "DA_Config_ScoreGrade a left join BM_Areas b on a.SchoolColumnId=b.ColumnID";
			string showField = "b.AreaName,a.*";
			string orderField = "ItemValue";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0001241C File Offset: 0x0001061C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("1=1");
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				stringBuilder.Append(" and SchoolColumnId=" + this.Area_Basic1.CurrentColumnId);
			}
			else
			{
				stringBuilder.AppendFormat(" and (a.SchoolColumnPath='{0}' OR a.SchoolColumnPath like '{0}|%')", this.Area_Basic1.CurrentColumnPath);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00012491 File Offset: 0x00010691
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00012499 File Offset: 0x00010699
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000124A4 File Offset: 0x000106A4
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Panel panel = e.Row.FindControl("pnlEdit") as Panel;
				if (base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()))
				{
					panel.Visible = false;
				}
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00012520 File Offset: 0x00010720
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this._modelScoreGrade = this._bllScoreGrade.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this._modelScoreGrade != null)
					{
						this._bllScoreGrade.Delete(this._modelScoreGrade.ID);
					}
				}
			}
			this.Bind();
		}

		// Token: 0x040001FC RID: 508
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040001FD RID: 509
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040001FE RID: 510
		private XSDA.Model.DA_Config_ScoreGrade _modelScoreGrade = new XSDA.Model.DA_Config_ScoreGrade();

		// Token: 0x040001FF RID: 511
		private XSDA.BLL.DA_Config_ScoreGrade _bllScoreGrade = new XSDA.BLL.DA_Config_ScoreGrade();

		// Token: 0x04000200 RID: 512
		protected HtmlForm form1;

		// Token: 0x04000201 RID: 513
		protected Panel PnlAdminTop;

		// Token: 0x04000202 RID: 514
		protected Area_Basic Area_Basic1;

		// Token: 0x04000203 RID: 515
		protected TextBox txtKeywords;

		// Token: 0x04000204 RID: 516
		protected Button btnSearch;

		// Token: 0x04000205 RID: 517
		protected GridView gvInfo;

		// Token: 0x04000206 RID: 518
		protected Panel pnlButtons;

		// Token: 0x04000207 RID: 519
		protected AspNetPager AspNetPager1;

		// Token: 0x04000208 RID: 520
		protected CheckBox chkAll1;

		// Token: 0x04000209 RID: 521
		protected Button btnDel;

		// Token: 0x0400020A RID: 522
		protected HtmlInputButton btnAdd;
	}
}
