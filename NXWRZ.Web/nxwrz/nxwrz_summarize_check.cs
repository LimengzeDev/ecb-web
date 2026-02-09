using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000024 RID: 36
	public class nxwrz_summarize_check : AdminCommonJC
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00014594 File Offset: 0x00012794
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack)
				{
					base.RoleLevel.Contains(4.ToString());
					if (base.modelAreaUser.ColumnDepth > 3)
					{
						this.InitPage();
						this.InitData();
						this.InitConrtol();
					}
				}
				if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
				{
					MessageBox.ResponseScript(this, "layer.msg('当前学校没有年级')");
				}
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00014638 File Offset: 0x00012838
		private void InitPage()
		{
			DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", this.modelTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.ddlGrade.Items.Add(new ListItem("请选择年级", ""));
				return;
			}
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataSource = dataTable;
			this.ddlGrade.DataBind();
			DataTable dataTable2 = new YunEdu.BLL.JC_TermInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", this.modelTerm.SchoolYear, base.modelAreaUser.ColumnID), "id").Tables[0];
			if (dataTable2.Rows.Count == 0)
			{
				this.ddlterm.Items.Add(new ListItem("请选择学期", ""));
				return;
			}
			this.ddlterm.DataTextField = "TermName";
			this.ddlterm.DataValueField = "ID";
			this.ddlterm.DataSource = dataTable2;
			this.ddlterm.DataBind();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00014790 File Offset: 0x00012990
		private void InitData()
		{
			if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择年级')");
				return;
			}
			string strWhere = string.Format("nxwrz_summarize.ColumnId={0}", base.modelAreaUser.ColumnID);
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("nxwrz_summarize ", strWhere, null);
			this.AspNetPager1.PageSize = 10;
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList("nxwrz_summarize ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", strWhere, "", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00014842 File Offset: 0x00012A42
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0001484A File Offset: 0x00012A4A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00014854 File Offset: 0x00012A54
		private void InitConrtol()
		{
			this.btnAdd.Visible = false;
			bool flag = this.bllduty_user.ExsitAuth(DateTime.Now, this.modeArea.UserId);
			if (flag)
			{
				this.btnAdd.Visible = true;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00014898 File Offset: 0x00012A98
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.bllsummarize.Delete(base.modelAreaUser.UserId))
			{
				MessageBox.Show(this, "删除成功!");
				return;
			}
			MessageBox.Show(this, "删除失败!");
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000148C9 File Offset: 0x00012AC9
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = (Label)e.Row.FindControl("lblTNames");
				int rowIndex = e.Row.RowIndex;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000148FD File Offset: 0x00012AFD
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00014905 File Offset: 0x00012B05
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0001490D File Offset: 0x00012B0D
		protected void ddlTrem_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0400018C RID: 396
		private Guid GradeId;

		// Token: 0x0400018D RID: 397
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400018E RID: 398
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400018F RID: 399
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000190 RID: 400
		private nxwrz_duty_users bllduty_user = new nxwrz_duty_users();

		// Token: 0x04000191 RID: 401
		private nxwrz_summarize bllsummarize = new nxwrz_summarize();

		// Token: 0x04000192 RID: 402
		protected HtmlForm form1;

		// Token: 0x04000193 RID: 403
		protected DropDownList ddlterm;

		// Token: 0x04000194 RID: 404
		protected DropDownList ddlGrade;

		// Token: 0x04000195 RID: 405
		protected Button btnSearch;

		// Token: 0x04000196 RID: 406
		protected Button btnAdd;

		// Token: 0x04000197 RID: 407
		protected GridView gvInfo;

		// Token: 0x04000198 RID: 408
		protected Panel pnlPage;

		// Token: 0x04000199 RID: 409
		protected AspNetPager AspNetPager1;

		// Token: 0x0400019A RID: 410
		protected HiddenField hidDutyId;

		// Token: 0x0400019B RID: 411
		protected HiddenField hidUserNo;

		// Token: 0x0400019C RID: 412
		protected Button btnDel;
	}
}
