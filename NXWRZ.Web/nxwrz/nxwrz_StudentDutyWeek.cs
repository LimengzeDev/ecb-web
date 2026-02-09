using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000023 RID: 35
	public class nxwrz_StudentDutyWeek : AdminCommonJC
	{
		// Token: 0x060000DB RID: 219 RVA: 0x0001405C File Offset: 0x0001225C
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack)
				{
					this.InitPage();
					this.InitData();
				}
				if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
				{
					MessageBox.ResponseScript(this, "layer.msg('当前学校没有年级')");
				}
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000140D8 File Offset: 0x000122D8
		private void InitPage()
		{
			DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1} and ID IN (SELECT GradeId FROM dbo.nxwrz_dutys WHERE Id IN (SELECT DutyId FROM dbo.nxwrz_duty_users WHERE UserId='{2}'))", this.modelTerm.SchoolYear, base.modelAreaUser.ColumnID, base.UserId), "OrderId").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.ddlGrade.Items.Add(new ListItem("暂无年级", ""));
				return;
			}
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataSource = dataTable;
			this.ddlGrade.DataBind();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00014190 File Offset: 0x00012390
		private void InitData()
		{
			if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
			{
				MessageBox.ResponseScript(this, "layer.msg('暂无年级')");
				return;
			}
			string text = string.Format("nxwrz_dutys.ColumnId={0} and TermId='{1}' ", base.modelAreaUser.ColumnID, this.modelTerm.ID.ToString());
			if (this.bllDutyWeek.GetRecordCount(text) > 0)
			{
				text += string.Format(" AND GradeId='{0}'", this.GradeId);
				text = text + "  AND Id IN (SELECT DutyId FROM dbo.nxwrz_duty_users WHERE UserId='" + base.UserId + "')";
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("nxwrz_dutys ", text, null);
				this.AspNetPager1.PageSize = 10;
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList("nxwrz_dutys ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", text, "WeekNum", null);
				this.gvInfo.DataBind();
				return;
			}
			this.AspNetPager1.RecordCount = 0;
			this.gvInfo.DataSource = null;
			this.gvInfo.DataBind();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000142C4 File Offset: 0x000124C4
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000142CC File Offset: 0x000124CC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblTNames");
				DataTable dataTable = this.bllDutyMember.GetList("dutyId='" + dataRowView["ID"] + "'").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!string.IsNullOrEmpty(dataRow["StudentCode"].ToString()))
					{
						Label label2 = label;
						label2.Text = label2.Text + dataRow["CName"].ToString() + "(学生),";
					}
					else
					{
						Label label3 = label;
						label3.Text = label3.Text + dataRow["CName"].ToString() + ",";
					}
				}
				if (label.Text.Length > 0)
				{
					label.Text = label.Text.Substring(0, label.Text.Length - 1);
				}
				this.modelDutyWeek = this.bllDutyWeek.GetModel(new Guid(dataRowView["ID"].ToString()));
				if (this.modelDutyWeek != null && this.modelDutyWeek.EndTime <= DateTime.Now)
				{
					HyperLink hyperLink = (HyperLink)e.Row.FindControl("lnkEdit");
					hyperLink.Visible = false;
				}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000144A0 File Offset: 0x000126A0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000144A8 File Offset: 0x000126A8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			Guid id;
			if (Guid.TryParse(this.hidDutyId.Value, out id) && this.hidUserNo.Value.Split(new char[]
			{
				','
			}).Length > 0)
			{
				if (this.bllDutyMember.SaveStudent(id, this.hidUserNo.Value, new Guid(base.UserId)))
				{
					MessageBox.ResponseScript(this, "layer.msg('添加成功')");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('添加失败')");
				}
				this.InitData();
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('数据错误,请重试')");
		}

		// Token: 0x0400017C RID: 380
		private int _nWeek;

		// Token: 0x0400017D RID: 381
		private Guid GradeId;

		// Token: 0x0400017E RID: 382
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400017F RID: 383
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000180 RID: 384
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000181 RID: 385
		private NXWRZ.BLL.nxwrz_dutys bllDutyWeek = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000182 RID: 386
		private NXWRZ.Model.nxwrz_dutys modelDutyWeek = new NXWRZ.Model.nxwrz_dutys();

		// Token: 0x04000183 RID: 387
		private NXWRZ.BLL.nxwrz_duty_users bllDutyMember = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x04000184 RID: 388
		protected HtmlForm form1;

		// Token: 0x04000185 RID: 389
		protected DropDownList ddlGrade;

		// Token: 0x04000186 RID: 390
		protected GridView gvInfo;

		// Token: 0x04000187 RID: 391
		protected Panel pnlPage;

		// Token: 0x04000188 RID: 392
		protected AspNetPager AspNetPager1;

		// Token: 0x04000189 RID: 393
		protected Button btnSave;

		// Token: 0x0400018A RID: 394
		protected HiddenField hidDutyId;

		// Token: 0x0400018B RID: 395
		protected HiddenField hidUserNo;
	}
}
