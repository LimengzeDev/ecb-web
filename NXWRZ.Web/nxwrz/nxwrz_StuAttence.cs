using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000020 RID: 32
	public class nxwrz_StuAttence : AdminCommonJC
	{
		// Token: 0x060000CB RID: 203 RVA: 0x000133C0 File Offset: 0x000115C0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.txtDataTime.Text = DateTime.Now.ToString("yyyy-MM-dd");
				this.hidDataTime.Value = DateTime.Now.ToString("yyyy-MM-dd");
				this.BindGrade();
				this.Bind();
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0001341C File Offset: 0x0001161C
		public void Bind()
		{
			string str = "";
			if (this.bll_Class.GetRecordCount("TeacherNo='" + base.UserName + "'") > 0)
			{
				str = " and TeacherNo='" + base.UserName + "'";
			}
			string strWhere = this.GetWhere() + str;
			string table = "JC_ClassInfos C  LEFT JOIN dbo.JC_GradeInfos G ON (C.GradeId = G.ID)  ";
			string orderId = " C.OrderId";
			this.gvInfoShow.DataSource = new NXWRZ.BLL.nxwrz_left_config().GetListByClass(strWhere, table, orderId);
			this.gvInfoShow.DataBind();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000134A4 File Offset: 0x000116A4
		public string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and GradeId IN (SELECT  ID FROM  dbo.JC_GradeInfos WHERE SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"') "
					}));
				}
			}
			if (this.ddlGrade.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and GradeId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00013584 File Offset: 0x00011784
		public void BindGrade()
		{
			string text = "";
			if (this.bll_Class.GetRecordCount("TeacherNo='" + base.UserName + "'") > 0)
			{
				text = " and ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE  TeacherNo='" + base.UserName + "')";
			}
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'",
						text
					}), "OrderId").Tables[0];
					this.ddlGrade.DataSource = dataSource;
					this.ddlGrade.DataValueField = "Id";
					this.ddlGrade.DataTextField = "GradeName";
					this.ddlGrade.DataBind();
				}
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000136B8 File Offset: 0x000118B8
		protected void gvInfoShow_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				Label label = (Label)e.Row.FindControl("lblCounts");
				Label label2 = (Label)e.Row.FindControl("lblLeave");
				Label label3 = (Label)e.Row.FindControl("lblRemarks");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("btnEdit");
				if (!string.IsNullOrEmpty(this.txtDataTime.Text.Trim()))
				{
					label.Text = new YunEdu.BLL.JC_StudentInfos().GetRecordCount(" ClassID='" + new Guid(dataRowView["Id"].ToString()) + "'  and StatusCode=1").ToString();
					if (this.bllstuAttencs.ExistsByClass(this.txtDataTime.Text.Trim(), new Guid(dataRowView["Id"].ToString())))
					{
						this.modelstuAttencs = this.bllstuAttencs.GetModel(this.txtDataTime.Text.Trim(), new Guid(dataRowView["Id"].ToString()));
						if (this.modelstuAttencs != null)
						{
							label2.Text = new NXWRZ.BLL.nxwrz_StuAttence_Detailed().GetRecordCount("StuAttenceId='" + this.modelstuAttencs.ID + "'").ToString();
							label3.Text = ((this.modelstuAttencs.Reason.Length > 40) ? (this.modelstuAttencs.Reason.Substring(0, 40) + "...") : this.modelstuAttencs.Reason);
						}
					}
				}
				if (this.bll_Class.GetRecordCount("TeacherNo='" + base.UserName + "'") <= 0)
				{
					hyperLink.Visible = false;
					return;
				}
				hyperLink.Visible = true;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000138C0 File Offset: 0x00011AC0
		protected void btnOpen_Click(object sender, EventArgs e)
		{
			this.Bind();
			this.hidDataTime.Value = Convert.ToDateTime(this.txtDataTime.Text.Trim()).ToString("yyyy-MM-dd");
		}

		// Token: 0x0400015A RID: 346
		private NXWRZ.Model.nxwrz_StuAttence modelstuAttencs = new NXWRZ.Model.nxwrz_StuAttence();

		// Token: 0x0400015B RID: 347
		private NXWRZ.BLL.nxwrz_StuAttence bllstuAttencs = new NXWRZ.BLL.nxwrz_StuAttence();

		// Token: 0x0400015C RID: 348
		private YunEdu.BLL.JC_ClassInfos bll_Class = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400015D RID: 349
		private YunEdu.Model.JC_ClassInfos model_CLass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400015E RID: 350
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x0400015F RID: 351
		public bool IsTeacher;

		// Token: 0x04000160 RID: 352
		protected HtmlForm form1;

		// Token: 0x04000161 RID: 353
		protected Panel Panel1;

		// Token: 0x04000162 RID: 354
		protected TextBox txtDataTime;

		// Token: 0x04000163 RID: 355
		protected DropDownList ddlGrade;

		// Token: 0x04000164 RID: 356
		protected Button Search;

		// Token: 0x04000165 RID: 357
		protected HiddenField hidDataTime;

		// Token: 0x04000166 RID: 358
		protected GridView gvInfoShow;
	}
}
