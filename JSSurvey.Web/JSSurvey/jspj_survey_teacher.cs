using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Security;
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
	// Token: 0x02000010 RID: 16
	public class jspj_survey_teacher : AdminCommonJC
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00008604 File Offset: 0x00006804
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMsg.Text = string.Empty;
			if (!string.IsNullOrEmpty(base.Request.QueryString["SurveyId"]))
			{
				this.Surveyid = base.Request.QueryString["Surveyid"];
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["Classid"]))
			{
				this.Classid = base.Request.QueryString["Classid"];
			}
			if (!base.IsPostBack)
			{
				DataTable dataTable = new JSSurvey.BLL.jspj_survey().GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					base.modelAreaUser.ColumnID,
					" and TermId='",
					base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID,
					"'and id IN(SELECT SurveyId FROM jspj_survey_detail WHERE TeacherUserId='",
					base.UserId,
					"')AND IsOpen=1 order by CreateDate desc"
				})).Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					this.lblMsg.Text = "没有可选的教师满意度调查";
				}
				else
				{
					this.ddlSurvey.Items.Clear();
					this.ddlSurvey.DataSource = dataTable;
					this.ddlSurvey.DataTextField = "Title";
					this.ddlSurvey.DataValueField = "ID";
					this.ddlSurvey.DataBind();
					this.ddlSurvey.SelectedValue = this.Surveyid;
					this.modelJspj_survey = new JSSurvey.BLL.jspj_survey().GetModel(new Guid(this.ddlSurvey.SelectedValue));
					DataTable dataTable2 = new JSSurvey.BLL.jspj_survey_grade().GetList("Id='" + this.modelJspj_survey.Id + "'").Tables[0];
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("'" + dataRow["GradeCode"] + "',");
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(this.modelJspj_survey.TermId);
					DataTable dt = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_ClassInfos", "classname,id", string.Concat(new object[]
					{
						"GradeId IN(SELECT ID FROM JC_GradeInfos WHERE GradeCode IN(",
						stringBuilder,
						")AND JC_GradeInfos.SchoolYear='",
						model.SchoolYear,
						"')AND ((SchoolId=",
						base.modelAreaUser.ColumnID,
						" AND SchoolYear='",
						model.SchoolYear,
						"' AND TeacherNo='",
						base.UserName,
						"')OR JC_ClassInfos.ID IN(SELECT ClassID FROM JC_Subjects WHERE TeacherNo='",
						base.UserName,
						"' AND SchoolYear='",
						model.SchoolYear,
						"'AND ColumnId=",
						base.modelAreaUser.ColumnID,
						")) order by orderid"
					}), null).Tables[0];
					YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "classname", "id", "请选择班级", "");
					DataTable dataSource = this.bllSuverItem.GetList(" Id IN (SELECT SelectItemId FROM dbo.jspj_survey_selectItems WHERE ID ='" + this.modelJspj_survey.Id + "')  Order By OrderId").Tables[0];
					this.ddlItems.DataSource = dataSource;
					this.ddlItems.DataTextField = "content";
					this.ddlItems.DataValueField = "Id";
					this.ddlItems.DataBind();
					this.ddlItems.Items.Insert(0, new ListItem("请选择问题", "-1"));
					this.ddlClass.SelectedValue = this.Classid;
					this.Bind();
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00008A98 File Offset: 0x00006C98
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008AA4 File Offset: 0x00006CA4
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.modelJspj_survey = new JSSurvey.BLL.jspj_survey().GetModel(new Guid(this.ddlSurvey.SelectedValue));
			if (this.modelJspj_survey != null && !string.IsNullOrEmpty(this.ddlClass.SelectedValue))
			{
				if (this.modelJspj_survey.IsOpen)
				{
					if (new JSSurvey.BLL.jspj_survey_detail().GetRecordCount(string.Concat(new object[]
					{
						"TeacherUserId='",
						base.UserId,
						"'and jspj_survey_detail.ClassId='",
						this.ddlClass.SelectedValue,
						"'and SurveyId='",
						this.modelJspj_survey.Id,
						"'"
					})) > 0)
					{
						string text = " and 1=1";
						if (this.ddlItems.SelectedValue != "-1")
						{
							text = text + " and ItemId='" + this.ddlItems.SelectedValue + "'";
							DataTable dataTable = new JSSurvey.BLL.jspj_model_level().GetList("ModelId='" + this.modelJspj_survey.ModelId + "' order by SortId").Tables[0];
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.sbClassData.Append(string.Concat(new object[]
								{
									"['",
									dataRow["Name"],
									"',",
									new JSSurvey.BLL.jspj_survey_detail().GetRecordCount(string.Concat(new object[]
									{
										"TeacherUserId='",
										base.UserId,
										"'and ClassId='",
										this.ddlClass.SelectedValue,
										"'and LevelId='",
										dataRow["id"],
										"'and SurveyId='",
										this.modelJspj_survey.Id,
										"'AND SubjectCode='",
										this.ddlSubject.SelectedValue,
										"'",
										text
									})),
									"],"
								}));
								this.sbData.Append(string.Concat(new object[]
								{
									"['",
									dataRow["Name"],
									"',",
									new JSSurvey.BLL.jspj_survey_detail().GetRecordCount(string.Concat(new object[]
									{
										"TeacherUserId='",
										base.UserId,
										"'and LevelId='",
										dataRow["id"],
										"'and SurveyId='",
										this.modelJspj_survey.Id,
										"'AND SubjectCode='",
										this.ddlSubject.SelectedValue,
										"'",
										text
									})),
									"],"
								}));
							}
						}
						else
						{
							this.NameList.Clear();
							this.ScoreList.Clear();
							this.NameList.Add("优秀");
							this.NameList.Add("良好");
							this.NameList.Add("合格");
							this.NameList.Add("不合格");
							this.ScoreList.Add(90);
							this.ScoreList.Add(80);
							this.ScoreList.Add(60);
							DataTable dataTable2 = new JSSurvey.BLL.jspj_survey_detail().GetList("SUM(Score) _count,SurveyId,UserId,TeacherUserId,SubjectCode,ClassId", " jspj_survey_detail ", string.Concat(new object[]
							{
								" TeacherUserId='",
								base.UserId,
								"'and ClassId='",
								this.ddlClass.SelectedValue,
								"' and SurveyId='",
								this.modelJspj_survey.Id,
								"'AND SubjectCode='",
								this.ddlSubject.SelectedValue,
								"' GROUP BY SurveyId,UserId,TeacherUserId,SubjectCode,ClassId"
							})).Tables[0];
							DataTable dataTable3 = new JSSurvey.BLL.jspj_survey_detail().GetList("SUM(Score) _count,SurveyId,UserId,TeacherUserId,SubjectCode", " jspj_survey_detail ", string.Concat(new object[]
							{
								" TeacherUserId='",
								base.UserId,
								"' and SurveyId='",
								this.modelJspj_survey.Id,
								"'AND SubjectCode='",
								this.ddlSubject.SelectedValue,
								"' GROUP BY SurveyId,UserId,TeacherUserId,SubjectCode"
							})).Tables[0];
							for (int i = 0; i < this.NameList.Count; i++)
							{
								int num;
								int num2;
								if (i == 0)
								{
									num = dataTable2.Select("_count>=90").Length;
									num2 = dataTable3.Select("_count>=90").Length;
								}
								else if (i == this.NameList.Count - 1)
								{
									num = dataTable2.Select("_count<60").Length;
									num2 = dataTable3.Select("_count<60").Length;
								}
								else
								{
									num = dataTable2.Select(string.Concat(new object[]
									{
										" _count<",
										this.ScoreList[i - 1],
										" and _count>=",
										this.ScoreList[i]
									})).Length;
									num2 = dataTable3.Select(string.Concat(new object[]
									{
										" _count<",
										this.ScoreList[i - 1],
										" and _count>=",
										this.ScoreList[i]
									})).Length;
								}
								this.sbClassData.Append(string.Concat(new object[]
								{
									"['",
									this.NameList[i],
									"',",
									num,
									"],"
								}));
								this.sbData.Append(string.Concat(new object[]
								{
									"['",
									this.NameList[i],
									"',",
									num2,
									"],"
								}));
							}
						}
						this.strTitle = this.modelJspj_survey.Title + this.ddlClass.SelectedItem.Text + "统计";
						this.strTotalTitle = this.modelJspj_survey.Title + "全年级总评统计";
					}
					else
					{
						this.lblMsg.Text = "暂无满意度！";
					}
				}
				else
				{
					this.lblMsg.Text = "暂未开放，无法查看。";
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00009258 File Offset: 0x00007458
		public string GetTeamName(Guid termId)
		{
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(termId);
			string result;
			if (model != null)
			{
				result = model.TermName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00009290 File Offset: 0x00007490
		public string GetStudentName(Guid studentId)
		{
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(studentId);
			string result;
			if (model != null)
			{
				result = model.StudentName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000092C4 File Offset: 0x000074C4
		public string GetClassName(Guid classId)
		{
			YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(classId);
			string result;
			if (model != null)
			{
				result = model.ClassName;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000092F8 File Offset: 0x000074F8
		public string GetRoleUserName(Guid userId)
		{
			string text = string.Empty;
			if (userId != Guid.Empty)
			{
				text = new YunEdu.BLL.aspnet_Users().GetCName(userId);
				MembershipUser user = Membership.GetUser(userId);
				if (user != null)
				{
					text += string.Format("【{0}】", new YunEdu.BLL.aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, userId));
				}
			}
			return text;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00009368 File Offset: 0x00007568
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"jspj_survey_teacher.aspx?MenuId=",
				base.Request.QueryString["MenuId"],
				"&Surveyid=",
				this.ddlSurvey.SelectedValue,
				"&Classid=",
				this.ddlClass.SelectedValue
			}));
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000093DB File Offset: 0x000075DB
		protected void AspNetPager1Not_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000093E5 File Offset: 0x000075E5
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000093F0 File Offset: 0x000075F0
		protected void ddlSurvey_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.modelJspj_survey = new JSSurvey.BLL.jspj_survey().GetModel(new Guid(this.ddlSurvey.SelectedValue));
			DataTable dataTable = new JSSurvey.BLL.jspj_survey_grade().GetList("Id='" + this.modelJspj_survey.Id + "'").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("'" + dataRow["GradeCode"] + "',");
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(this.modelJspj_survey.TermId);
			DataTable dt = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_Subjects INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID = JC_Subjects.ClassID", "ClassID,JC_ClassInfos.ClassName", string.Concat(new object[]
			{
				"JC_Subjects.TeacherNo='",
				base.UserName,
				"'AND JC_Subjects.GradeID IN (SELECT id FROM JC_GradeInfos WHERE JC_GradeInfos.GradeCode IN (",
				stringBuilder,
				") AND JC_GradeInfos.SchoolColumnId=",
				this.modelJspj_survey.SchoolColumnId,
				" AND JC_GradeInfos.SchoolYear='",
				model.SchoolYear,
				"') order by orderid"
			}), null).Tables[0];
			YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "classname", "classid", "请选择班级", "");
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000095BC File Offset: 0x000077BC
		protected void ddlItems_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlItems.SelectedValue))
			{
				this.Bind();
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000095E8 File Offset: 0x000077E8
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ddlSubject.Visible = false;
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue))
			{
				this.ddlSubject.Items.Clear();
				this.ddlSubject.DataSource = JSSurvey.Common.GetRecordByPageOrder.GetModel("jspj_survey_detail left JOIN Site_Dictionary ON DictTypeId=28 AND DictValue=SubjectCode", "DISTINCT(DictText) Name,SubjectCode", string.Concat(new string[]
				{
					"SurveyId='",
					this.ddlSurvey.SelectedValue,
					"'AND TeacherUserId='",
					base.UserId,
					"'AND ClassID='",
					this.ddlClass.SelectedValue,
					"'"
				}), null);
				this.ddlSubject.DataTextField = "name";
				this.ddlSubject.DataValueField = "subjectcode";
				this.ddlSubject.DataBind();
				this.ddlSubject.Visible = true;
				this.Bind();
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000096DD File Offset: 0x000078DD
		protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040000A8 RID: 168
		private JSSurvey.Model.jspj_survey modelJspj_survey = new JSSurvey.Model.jspj_survey();

		// Token: 0x040000A9 RID: 169
		private JSSurvey.BLL.jspj_survey_items bllSuverItem = new JSSurvey.BLL.jspj_survey_items();

		// Token: 0x040000AA RID: 170
		public string strTitle = string.Empty;

		// Token: 0x040000AB RID: 171
		public string strTotalTitle = string.Empty;

		// Token: 0x040000AC RID: 172
		public StringBuilder sbClassData = new StringBuilder();

		// Token: 0x040000AD RID: 173
		public StringBuilder sbData = new StringBuilder();

		// Token: 0x040000AE RID: 174
		private string Surveyid = string.Empty;

		// Token: 0x040000AF RID: 175
		private string Classid = string.Empty;

		// Token: 0x040000B0 RID: 176
		private List<string> NameList = new List<string>();

		// Token: 0x040000B1 RID: 177
		private List<int> ScoreList = new List<int>();

		// Token: 0x040000B2 RID: 178
		protected HtmlForm form1;

		// Token: 0x040000B3 RID: 179
		protected Label lblMsg;

		// Token: 0x040000B4 RID: 180
		protected Panel pnlSearch;

		// Token: 0x040000B5 RID: 181
		protected DropDownList ddlSurvey;

		// Token: 0x040000B6 RID: 182
		protected DropDownList ddlItems;

		// Token: 0x040000B7 RID: 183
		protected DropDownList ddlClass;

		// Token: 0x040000B8 RID: 184
		protected DropDownList ddlSubject;

		// Token: 0x040000B9 RID: 185
		protected Literal liData;
	}
}
