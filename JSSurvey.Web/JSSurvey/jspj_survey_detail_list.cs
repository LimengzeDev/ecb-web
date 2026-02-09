using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Common;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000B RID: 11
	public class jspj_survey_detail_list : AdminCommonJC
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000058F0 File Offset: 0x00003AF0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.modelAreaUser.ColumnDepth < 4)
			{
				throw new Exception("你不是学校级别用户，没有权限");
			}
			if (!base.IsPostBack)
			{
				this.BindSurver();
				this.BindGrade();
				if (base.RoleLevel.Contains(7.ToString()))
				{
					this.pnlGradeClass.Visible = false;
					this.Bind();
				}
				else if (!base.RoleLevel.Contains(7.ToString()))
				{
					this.gvInfo.Columns[this.gvInfo.Columns.Count - 1].Visible = false;
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000059B4 File Offset: 0x00003BB4
		private void Bind()
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue))
			{
				DataTable dataSource = JSSurvey.Common.GetRecordByPageOrder.GetModel("JC_Subjects inner join Site_Dictionary on DictTypeId=28 and DictValue=SubjectCode inner join UserInfos on UserNo=TeacherNo", "UserInfos.TName,DictText,SubjectCode,TeacherNo,ClassId", this.GetWhere(), null).Tables[0];
				YunEdu.Model.JC_ClassInfos jc_ClassInfos = new YunEdu.Model.JC_ClassInfos();
				if (base.RoleLevel.Contains(7.ToString()))
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
					if (model != null)
					{
						jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(model.ClassID);
					}
				}
				else
				{
					jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.ddlClass.SelectedValue));
				}
				this.gvInfo.DataSource = dataSource;
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005A90 File Offset: 0x00003C90
		private string GetWhere()
		{
			this.modelJspj_survey = this.bll_Surver.GetModel(new Guid(this.ddlSurvey.SelectedValue));
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new object[]
			{
				"GradeID IN(SELECT ID FROM JC_GradeInfos WHERE JC_GradeInfos.GradeCode IN(SELECT jspj_survey_grade.GradeCode FROM jspj_survey_grade WHERE jspj_survey_grade.Id='",
				this.modelJspj_survey.Id,
				"') AND JC_GradeInfos.SchoolYear='",
				new YunEdu.BLL.JC_TermInfos().GetModel(this.modelJspj_survey.TermId).SchoolYear,
				"') and StatusCode=1"
			}));
			if (base.RoleLevel.Contains(7.ToString()))
			{
				stringBuilder.AppendLine(" and ClassID=(select ClassID from JC_StudentInfos where ID='" + base.UserId + "') ");
			}
			else if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue.Trim()) && this.ddlClass.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and ClassId='" + this.ddlClass.SelectedValue + "' ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00005BD0 File Offset: 0x00003DD0
		private void BindSurver()
		{
			string text = " and 1=1";
			if (base.RoleLevel.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
				if (model != null)
				{
					YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeID);
					text = text + " and Id IN ( SELECT Id FROM dbo.jspj_survey_grade WHERE GradeCode='" + model2.GradeCode + "')";
				}
			}
			this.ddlSurvey.Items.Clear();
			this.ddlSurvey.DataSource = this.bll_Surver.GetList(string.Concat(new object[]
			{
				"SchoolColumnId=",
				base.modelAreaUser.ColumnID,
				" and StartDate<='",
				DateTime.Now,
				"'and TermId='",
				base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
				"' ",
				text,
				" order by CreateDate desc"
			})).Tables[0];
			this.ddlSurvey.DataTextField = "Title";
			this.ddlSurvey.DataValueField = "ID";
			this.ddlSurvey.DataBind();
			if (this.ddlSurvey.Items.Count == 0)
			{
				this.lblMsg.Text = "没有可选的教师满意度";
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005D68 File Offset: 0x00003F68
		private void BindGrade()
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue))
			{
				this.modelJspj_survey = this.bll_Surver.GetModel(new Guid(this.ddlSurvey.SelectedValue));
				if (this.modelJspj_survey != null)
				{
					YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlGrade, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_GradeInfos inner join jspj_survey_grade on JC_GradeInfos.GradeCode=jspj_survey_grade.GradeCode and jspj_survey_grade.Id='" + this.modelJspj_survey.Id + "'", "GradeName,JC_GradeInfos.ID", string.Concat(new object[]
					{
						"SchoolColumnId=",
						this.modelJspj_survey.SchoolColumnId,
						" and SchoolYear='",
						new YunEdu.BLL.JC_TermInfos().GetModel(this.modelJspj_survey.TermId).SchoolYear,
						"' order by orderId"
					}), null).Tables[0], "", "GradeName", "id", "请选择", "");
				}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005E74 File Offset: 0x00004074
		private void BindClass()
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()))
			{
				DataTable dt = new YunEdu.BLL.JC_ClassInfos().GetList(0, " GradeId='" + this.ddlGrade.SelectedValue + "'", "orderId").Tables[0];
				YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "id", "请选择", "");
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00005EFC File Offset: 0x000040FC
		public bool IsComment(Guid ClassId, string TeacherNo, string SubjectCode)
		{
			bool result = false;
			YunEdu.Model.UserInfos modelByUserNo = new YunEdu.BLL.UserInfos().GetModelByUserNo(TeacherNo);
			this.modelJspj_survey = this.bll_Surver.GetModel(new Guid(this.ddlSurvey.SelectedValue));
			if (modelByUserNo != null && this.modelJspj_survey != null)
			{
				if (this.bllSurvey_detail.GetRecordCount(string.Concat(new object[]
				{
					"TeacherUserId='",
					modelByUserNo.UserID,
					"'and SurveyId='",
					this.modelJspj_survey.Id,
					"'and ClassId='",
					ClassId,
					"' and SubjectCode= '",
					SubjectCode,
					"' and UserId='",
					base.UserId,
					"'"
				})) > 0)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005FF4 File Offset: 0x000041F4
		public bool IsSurveyDate()
		{
			Guid empty = Guid.Empty;
			bool result = false;
			DataTable dataTable = this.bll_Surver.GetList("TermId='" + this.ddlSurvey.SelectedValue + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				if (Convert.ToDateTime(dataTable.Rows[0]["EndDate"]).Date < DateTime.Now.Date)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000609D File Offset: 0x0000429D
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000060A8 File Offset: 0x000042A8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ddlSurvey.SelectedValue))
			{
				this.lblMsg.Text = "请选择满意度";
			}
			else if (!base.RoleLevel.Contains(7.ToString()) && (string.IsNullOrEmpty(this.ddlGrade.SelectedValue) || string.IsNullOrEmpty(this.ddlClass.SelectedValue)))
			{
				this.lblMsg.Text = "请选择年级、班级";
			}
			else
			{
				this.Bind();
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00006148 File Offset: 0x00004348
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Panel panel = e.Row.FindControl("pnlEdit") as Panel;
				Label label = e.Row.FindControl("lblStatus") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				if (this.IsComment((Guid)dataRowView["ClassID"], dataRowView["TeacherNo"].ToString(), dataRowView["SubjectCode"].ToString()))
				{
					label.Text = "已评";
					panel.Visible = false;
					label.ForeColor = Color.Green;
				}
				else
				{
					label.Text = "未评";
					panel.Visible = true;
					label.ForeColor = Color.Red;
				}
				if (this.IsSurveyDate())
				{
					label.Text = "未评,已过期";
					label.ForeColor = Color.Red;
					panel.Visible = false;
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000625F File Offset: 0x0000445F
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass();
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00006269 File Offset: 0x00004469
		protected void ddlTerm_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindGrade();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006274 File Offset: 0x00004474
		protected void ddlSurvey_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlSurvey.SelectedValue.Trim()))
			{
				this.BindGrade();
			}
			else
			{
				this.ddlGrade.Items.Clear();
				this.ddlGrade.Items.Insert(0, new ListItem("==年级==", Guid.Empty.ToString()));
			}
			if (string.IsNullOrEmpty(this.ddlSurvey.SelectedValue))
			{
				this.lblMsg.Text = "请选择满意度";
			}
			else if (!base.RoleLevel.Contains(7.ToString()) && (string.IsNullOrEmpty(this.ddlGrade.SelectedValue) || string.IsNullOrEmpty(this.ddlClass.SelectedValue)))
			{
				this.lblMsg.Text = "请选择年级、班级";
			}
			else
			{
				this.Bind();
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006378 File Offset: 0x00004578
		protected void btnchaxun_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllSurvey_detail.GetList("COUNT(UserId),UserId,TeacherUserId,ItemId ,SubjectCode", "[jspj_survey_detail]", "CreateDate>'2017-12-01' group by UserId,TeacherUserId,ItemId,SubjectCode having COUNT(UserId)>1 order by UserId").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataTable dataTable2 = this.bllSurvey_detail.GetList(string.Concat(new object[]
				{
					"UserId='",
					dataRow["UserId"],
					"' AND TeacherUserId='",
					dataRow["TeacherUserId"],
					"' AND ItemId='",
					dataRow["ItemId"],
					"' AND SubjectCode='",
					dataRow["SubjectCode"],
					"' ORDER BY CreateDate "
				})).Tables[0];
				int num = 1;
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (num > 1)
					{
						this.bllSurvey_detail.Delete(new Guid(dataRow2["Id"].ToString()));
					}
					num++;
				}
			}
		}

		// Token: 0x04000059 RID: 89
		private JSSurvey.BLL.jspj_survey_detail bllSurvey_detail = new JSSurvey.BLL.jspj_survey_detail();

		// Token: 0x0400005A RID: 90
		private JSSurvey.Model.jspj_survey_detail modelSurver_detail = new JSSurvey.Model.jspj_survey_detail();

		// Token: 0x0400005B RID: 91
		private JSSurvey.Model.jspj_survey modelJspj_survey = new JSSurvey.Model.jspj_survey();

		// Token: 0x0400005C RID: 92
		private JSSurvey.BLL.jspj_survey bll_Surver = new JSSurvey.BLL.jspj_survey();

		// Token: 0x0400005D RID: 93
		protected HtmlForm form1;

		// Token: 0x0400005E RID: 94
		protected Label lblMsg;

		// Token: 0x0400005F RID: 95
		protected Panel pnlSearch;

		// Token: 0x04000060 RID: 96
		protected DropDownList ddlSurvey;

		// Token: 0x04000061 RID: 97
		protected Panel pnlGradeClass;

		// Token: 0x04000062 RID: 98
		protected DropDownList ddlGrade;

		// Token: 0x04000063 RID: 99
		protected DropDownList ddlClass;

		// Token: 0x04000064 RID: 100
		protected Button btnSearch;

		// Token: 0x04000065 RID: 101
		protected Button btnchaxun;

		// Token: 0x04000066 RID: 102
		protected CustomValidator CustomValidator1;

		// Token: 0x04000067 RID: 103
		protected GridView gvInfo;
	}
}
