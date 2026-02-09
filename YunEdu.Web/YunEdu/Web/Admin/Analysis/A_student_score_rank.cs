using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Analysis
{
	// Token: 0x0200011B RID: 283
	public class A_student_score_rank : AdminCommonJC
	{
		// Token: 0x0600078B RID: 1931 RVA: 0x000A4270 File Offset: 0x000A2470
		protected void Page_Load(object sender, EventArgs e)
		{
			string testId = "";
			if (base.Request.QueryString["testId"] != null)
			{
				testId = base.Request.QueryString["testId"].ToString();
			}
			if (base.Request.QueryString["StudentId"] != null)
			{
				this.strStudentId = base.Request.QueryString["StudentId"].ToString();
			}
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				this.btnBack.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.BindData(testId, this.strStudentId);
			}
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000A4338 File Offset: 0x000A2538
		private void BindData(string testId, string studentId = "")
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos model;
			if (!string.IsNullOrEmpty(studentId))
			{
				model = jc_StudentInfos.GetModel(new Guid(studentId));
			}
			else
			{
				model = jc_StudentInfos.GetModel(new Guid(base.UserId));
			}
			Dictionary<string, StringBuilder> dictionary = new Dictionary<string, StringBuilder>();
			if (model != null)
			{
				this.dsSubjects = this.bllTestScore.GetSubjects(model.ClassID.ToString());
				if (this.dsSubjects != null && this.dsSubjects.Tables.Count > 0 && this.dsSubjects.Tables[0].Rows.Count > 0)
				{
					this.rptSubjects.DataSource = this.dsSubjects.Tables[0];
					this.rptSubjects.DataBind();
					this.rptSubjectDetail.DataSource = this.dsSubjects.Tables[0];
					this.rptSubjectDetail.DataBind();
				}
				this.dsRank = this.bllTestScore.GetUserRank(model.ID.ToString(), model.ClassID.ToString(), model.GradeID.ToString(), out dictionary);
				if (this.dsRank != null && this.dsRank.Tables.Count > 0 && this.dsRank.Tables[0].Rows.Count > 0)
				{
					this.rptData.DataSource = this.dsRank.Tables[0];
					this.rptData.DataBind();
					if (dictionary != null && dictionary.Count > 0)
					{
						if (dictionary["SubjectClassRank"].Length > 0)
						{
							this._subjectClassRankData = dictionary["SubjectClassRank"].ToString();
						}
						if (dictionary["SubjectGradeRank"].Length > 0)
						{
							this._subjectGradeRankData = dictionary["SubjectGradeRank"].ToString();
						}
						if (dictionary["dicTotalRank"].Length > 0)
						{
							this._totalRankData = dictionary["dicTotalRank"].ToString();
						}
						if (dictionary["Tests"].Length > 0)
						{
							this._xData = dictionary["Tests"].ToString();
						}
					}
				}
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>parent.$('#loading').hide();</script>");
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000A45BC File Offset: 0x000A27BC
		protected void rptData_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				Literal literal = e.Item.FindControl("litData") as Literal;
				if (literal == null)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<tr>");
				foreach (object obj in this.dsRank.Tables[0].Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					stringBuilder.AppendFormat("<td>{0}</td>", dataRowView[dataColumn.ColumnName]);
				}
				stringBuilder.Append("</tr>");
				literal.Text = stringBuilder.ToString();
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000A46B4 File Offset: 0x000A28B4
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/admin/Analysis/A_student_score.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&studentId=",
				this.strStudentId,
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&ctlId=",
				base.Request.QueryString["SecondPctlId"],
				"&TopPctlId=",
				base.Request.QueryString["TopPctlId"],
				"&preUrl=",
				base.Request.QueryString["preUrl"]
			}));
		}

		// Token: 0x04000E41 RID: 3649
		public string _subjectClassRankData = "[]";

		// Token: 0x04000E42 RID: 3650
		public string _subjectGradeRankData = "[]";

		// Token: 0x04000E43 RID: 3651
		public string _totalRankData = "[]";

		// Token: 0x04000E44 RID: 3652
		public string _xData = "[]";

		// Token: 0x04000E45 RID: 3653
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04000E46 RID: 3654
		private DataSet dsRank = new DataSet();

		// Token: 0x04000E47 RID: 3655
		private DataSet dsSubjects = new DataSet();

		// Token: 0x04000E48 RID: 3656
		private string strStudentId = "";

		// Token: 0x04000E49 RID: 3657
		private string _preUrl = string.Empty;

		// Token: 0x04000E4A RID: 3658
		protected HtmlForm form1;

		// Token: 0x04000E4B RID: 3659
		protected Repeater rptSubjects;

		// Token: 0x04000E4C RID: 3660
		protected Repeater rptSubjectDetail;

		// Token: 0x04000E4D RID: 3661
		protected Repeater rptData;

		// Token: 0x04000E4E RID: 3662
		protected Button btnBack;
	}
}
