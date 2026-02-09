using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000025 RID: 37
	public class Student_Score : Page
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000F6CC File Offset: 0x0000D8CC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.strStudentId = base.Request.QueryString["id"].ToString();
			}
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				this.btnBack.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.BindData(this.strStudentId);
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000F76C File Offset: 0x0000D96C
		private void BindData(string studentId)
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(new Guid(this.strStudentId));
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
				else
				{
					this.lvmsg.Visible = true;
					this.lvmsg.Text = "<tr><td colspan='5'>暂无考试成绩</td></tr>";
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

		// Token: 0x060000CB RID: 203 RVA: 0x0000FA4C File Offset: 0x0000DC4C
		protected void rptData_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView dataRowView = e.Item.DataItem as DataRowView;
				Literal literal = e.Item.FindControl("litData") as Literal;
				if (literal != null)
				{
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
		}

		// Token: 0x04000199 RID: 409
		public string _subjectClassRankData = "[]";

		// Token: 0x0400019A RID: 410
		public string _subjectGradeRankData = "[]";

		// Token: 0x0400019B RID: 411
		public string _totalRankData = "[]";

		// Token: 0x0400019C RID: 412
		public string _xData = "[]";

		// Token: 0x0400019D RID: 413
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x0400019E RID: 414
		private DataSet dsRank = new DataSet();

		// Token: 0x0400019F RID: 415
		private DataSet dsSubjects = new DataSet();

		// Token: 0x040001A0 RID: 416
		private string strStudentId = Guid.Empty.ToString();

		// Token: 0x040001A1 RID: 417
		private string _preUrl = string.Empty;

		// Token: 0x040001A2 RID: 418
		protected HtmlForm form1;

		// Token: 0x040001A3 RID: 419
		protected Button btnBack;

		// Token: 0x040001A4 RID: 420
		protected Repeater rptSubjects;

		// Token: 0x040001A5 RID: 421
		protected Repeater rptSubjectDetail;

		// Token: 0x040001A6 RID: 422
		protected Repeater rptData;

		// Token: 0x040001A7 RID: 423
		protected Literal lvmsg;
	}
}
