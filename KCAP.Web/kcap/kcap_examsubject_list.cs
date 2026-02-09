using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace KCAP.Web.kcap
{
	// Token: 0x02000008 RID: 8
	public class kcap_examsubject_list : AdminCommonJC
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000047C0 File Offset: 0x000029C0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ExamId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00004820 File Offset: 0x00002A20
		public void Bind()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("kcap_exam_subject");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(" *");
			string where = this.GetWhere();
			string orderField = "BeginTime";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(stringBuilder.ToString(), where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(stringBuilder.ToString(), this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, stringBuilder2.ToString(), where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000048BC File Offset: 0x00002ABC
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" ExamId='" + this.ExamId + "' ");
			if (!string.IsNullOrEmpty(this.txtSta.Text.Trim()))
			{
				stringBuilder.Append(" AND BeginTime>='" + this.txtSta.Text.Trim() + "'");
			}
			if (!string.IsNullOrEmpty(this.txtEnd.Text.Trim()))
			{
				stringBuilder.Append(" AND EndTime<='" + this.txtEnd.Text.Trim() + "'");
			}
			if (!string.IsNullOrEmpty(this.txtSearch.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',ExamSubject)>0 ", DataSecurity.FilteSQLStrAll(this.txtSearch.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000049B9 File Offset: 0x00002BB9
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000049C3 File Offset: 0x00002BC3
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000049D0 File Offset: 0x00002BD0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_exam = this.bll_exam.GetModel(this.ExamId);
				this.model_subject = this.bll_subject.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_exam != null)
				{
					Label label = (Label)e.Row.FindControl("lblGrade");
					YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(this.model_exam.GradeId);
					if (model != null)
					{
						label.Text = model.GradeName;
					}
					Label label2 = (Label)e.Row.FindControl("lblExamName");
					label2.Text = this.model_exam.ExamName;
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lblDelete");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('该操作不可恢复！是否删除?');");
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004B10 File Offset: 0x00002D10
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Del")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				if (this.bll_subject.Delete(new Guid(g)))
				{
					this.Bind();
					MessageBox.Show(this, "删除成功!");
				}
				else
				{
					MessageBox.Show(this, "删除出错!");
				}
			}
		}

		// Token: 0x04000034 RID: 52
		public Guid ExamId = Guid.Empty;

		// Token: 0x04000035 RID: 53
		private KCAP.BLL.kcap_exam bll_exam = new KCAP.BLL.kcap_exam();

		// Token: 0x04000036 RID: 54
		private KCAP.Model.kcap_exam model_exam = new KCAP.Model.kcap_exam();

		// Token: 0x04000037 RID: 55
		private KCAP.BLL.kcap_exam_subject bll_subject = new KCAP.BLL.kcap_exam_subject();

		// Token: 0x04000038 RID: 56
		private KCAP.Model.kcap_exam_subject model_subject = new KCAP.Model.kcap_exam_subject();

		// Token: 0x04000039 RID: 57
		protected HtmlForm form1;

		// Token: 0x0400003A RID: 58
		protected Panel Panel1;

		// Token: 0x0400003B RID: 59
		protected Label lblDate;

		// Token: 0x0400003C RID: 60
		protected TextBox txtSta;

		// Token: 0x0400003D RID: 61
		protected TextBox txtEnd;

		// Token: 0x0400003E RID: 62
		protected Label lblSerch;

		// Token: 0x0400003F RID: 63
		protected TextBox txtSearch;

		// Token: 0x04000040 RID: 64
		protected Button btnSearch;

		// Token: 0x04000041 RID: 65
		protected HtmlInputButton btnAdd;

		// Token: 0x04000042 RID: 66
		protected GridView gvInfo;

		// Token: 0x04000043 RID: 67
		protected AspNetPager AspNetPager1;
	}
}
