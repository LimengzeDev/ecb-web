using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200003F RID: 63
	public class ecb_PersonalTimeTable_list : AdminCommonJC
	{
		// Token: 0x0600017E RID: 382 RVA: 0x0001CB40 File Offset: 0x0001AD40
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["userId"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["userId"], out this.userId);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001CBC0 File Offset: 0x0001ADC0
		public string GetSubjectName(string SubjectCode, string DictText, DataTable dtSubject)
		{
			string result = string.Empty;
			bool flag = !string.IsNullOrEmpty(DictText);
			if (flag)
			{
				result = DictText;
			}
			else
			{
				bool flag2 = SubjectCode == "CM";
				if (flag2)
				{
					result = "班会";
				}
				else
				{
					bool flag3 = SubjectCode == "0";
					if (flag3)
					{
						result = "自习";
					}
					else
					{
						bool flag4 = SubjectCode == "AMStudy";
						if (flag4)
						{
							result = "早自习";
						}
						else
						{
							DataRow[] array = dtSubject.Select("DictValue='" + SubjectCode + "'");
							bool flag5 = array.Length != 0;
							if (flag5)
							{
								result = array[0]["DictText"].ToString();
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		public string GetTeacherName(string SubjectCode, DataTable dtCourse)
		{
			string result = string.Empty;
			bool flag = SubjectCode != "CM" && SubjectCode != "0" && SubjectCode != "AMStudy";
			if (flag)
			{
				DataRow[] array = dtCourse.Select(" SubjectCode='" + SubjectCode + "' ");
				bool flag2 = array.Length != 0;
				if (flag2)
				{
					result = array[0]["TName"].ToString();
				}
			}
			return result;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001CCFC File Offset: 0x0001AEFC
		public void Bind()
		{
			string a = base.Request.QueryString["module"];
			this.lblTitle.Text = "个人课表";
			bool flag = this.userId != Guid.Empty;
			if (flag)
			{
				this.lblTitle.Text = "我的课表";
				this.pnlSearch.Visible = false;
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(this.userId);
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(this.userId);
				bool flag2 = modelByUserId != null;
				if (flag2)
				{
					this.lblTitle.Text = modelByUserId.TName + "的课表";
					YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID));
					int teacherMaxNum = this.bll_TimeTable.GetTeacherMaxNum(modelByUserId.UserNo, curTerm.ID);
					DataTable dataTable = this.bll_TimeTable.GetTeacherTimeTableList(modelByUserId.UserNo, curTerm.ID).Tables[0];
					bool flag3 = dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["ClassId"].ToString());
					if (flag3)
					{
						this.BindTimeTable(teacherMaxNum, dataTable, "terTimeTable", new Guid(dataTable.Rows[0]["ClassId"].ToString()));
					}
				}
				else
				{
					bool flag4 = model != null;
					if (flag4)
					{
						this.lblTitle.Text = model.StudentName + "的课表";
						this.BindStudent(model.ID.ToString());
					}
					else
					{
						this.lalTimeTable.Text = this.GetTimeTable();
					}
				}
				this.btnSearch.Visible = false;
			}
			else
			{
				bool flag5 = base.RoleLevel.Contains(6.ToString()) && a == "teacher";
				if (flag5)
				{
					this.lblTitle.Text = "我的课表";
					this.pnlSearch.Visible = false;
					YunEdu.Model.UserInfos modelByUserId2 = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(base.UserId));
					bool flag6 = modelByUserId2 != null;
					if (flag6)
					{
						YunEdu.Model.JC_TermInfos curTerm2 = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID));
						int teacherMaxNum2 = this.bll_TimeTable.GetTeacherMaxNum(modelByUserId2.UserNo, curTerm2.ID);
						DataTable dataTable2 = this.bll_TimeTable.GetTeacherTimeTableList(modelByUserId2.UserNo, curTerm2.ID).Tables[0];
						bool flag7 = dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable2.Rows[0]["ClassId"].ToString());
						if (flag7)
						{
							this.BindTimeTable(teacherMaxNum2, dataTable2, "terTimeTable", new Guid(dataTable2.Rows[0]["ClassId"].ToString()));
						}
					}
					else
					{
						this.lalTimeTable.Text = this.GetTimeTable();
					}
					this.btnSearch.Visible = false;
				}
				else
				{
					bool flag8 = base.RoleLevel.Contains(7.ToString()) && a == "student";
					if (flag8)
					{
						this.lblTitle.Text = "我的课表";
						this.pnlSearch.Visible = false;
						this.BindStudent(base.UserId);
						this.btnSearch.Visible = false;
					}
					else
					{
						bool flag9 = base.RoleLevel.Contains(8.ToString()) && a == "parent";
						if (flag9)
						{
							this.lblTitle.Text = "小孩课表";
							this.Area_Basic1.Visible = false;
							YunEdu.Model.JC_FamilyInfos modelByUserId3 = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(base.UserId);
							bool flag10 = modelByUserId3 != null;
							if (flag10)
							{
								DataTable dataTable3 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new string[]
								{
									"ID IN (SELECT StudentId FROM dbo.JC_StudentFamily WHERE  FamilyId='",
									modelByUserId3.ID.ToString(),
									"') and ColumnId=",
									base.modelAreaUser.ColumnID.ToString(),
									" ORDER BY StudentName"
								})).Tables[0];
								bool flag11 = dataTable3.Rows.Count > 0;
								if (flag11)
								{
									this.ddlChilden.Style.Add("display", "inline-block");
									foreach (object obj in dataTable3.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										this.ddlChilden.Items.Add(new ListItem(dataRow["StudentName"].ToString(), dataRow["ID"].ToString()));
									}
									this.BindStudent(this.ddlChilden.SelectedValue);
								}
							}
						}
						else
						{
							this.pnlSearch.Visible = false;
							this.lalTimeTable.Text = this.GetTimeTable();
						}
					}
				}
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0001D290 File Offset: 0x0001B490
		private void BindStudent(string StudentId)
		{
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(StudentId));
			bool flag = model != null;
			if (flag)
			{
				this.modelClass = new ECB.PC.BLL.JC_ClassInfos().GetModel(model.ClassID);
				bool flag2 = this.modelClass != null;
				if (flag2)
				{
					this.id = this.modelClass.ID;
					int maxNumber = this.bll_TimeTable.GetMaxNumber(string.Concat(new string[]
					{
						" a.ClassId='",
						this.modelClass.ID.ToString(),
						"' AND a.TermId = '",
						((new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(base.modelAreaUser.ColumnID)).ID : Guid.Empty).ToString(),
						"' AND StartTime IS NOT NULL"
					}));
					DataTable dtClassTimeTable = this.bll_TimeTable.GetCourseTimeTableList("ClassId='" + this.modelClass.ID.ToString() + "' AND StartTime IS NOT NULL", " a.Weekday, a.Number").Tables[0];
					this.BindTimeTable(maxNumber, dtClassTimeTable, "stuTimeTable", model.ClassID);
				}
				else
				{
					this.lalTimeTable.Text = this.GetTimeTable();
				}
			}
			else
			{
				this.lalTimeTable.Text = this.GetTimeTable();
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001D41C File Offset: 0x0001B61C
		public void BindTimeTable(int _maxNum, DataTable dtClassTimeTable, string _type, Guid classId)
		{
			bool flag = _maxNum < 8;
			if (flag)
			{
				_maxNum = 8;
			}
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dtSubject = new YunEdu.BLL.Site_Dictionary().GetList(" DictTypeId=28").Tables[0];
			DataTable dtCourse = null;
			bool flag2 = this.id != Guid.Empty;
			if (flag2)
			{
				ECB.PC.BLL.JC_Subjects jc_Subjects = new ECB.PC.BLL.JC_Subjects();
				string str = "ClassID='";
				Guid guid = this.id;
				dtCourse = jc_Subjects.GetClassTeacher(str + guid.ToString() + "'").Tables[0];
			}
			bool flag3 = dtClassTimeTable.Rows.Count > 0 && _maxNum > 0;
			if (flag3)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				bool flag4 = _type == "stuTimeTable";
				if (flag4)
				{
					DataTable dataTable = new ECB.PC.BLL.JC_TimetableConfig().GetLessonType((new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID) != null) ? new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID).ID : Guid.Empty, base.modelAreaUser.ColumnID, classId).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num5 = int.Parse(dataRow["Count"].ToString());
						string text = dataRow["LessonType"].ToString();
						string a = text;
						if (!(a == "0"))
						{
							if (!(a == "1"))
							{
								if (!(a == "2"))
								{
									if (a == "3")
									{
										num4 = num5;
									}
								}
								else
								{
									num3 = num5;
								}
							}
							else
							{
								num2 = num5;
							}
						}
						else
						{
							num = num5;
						}
					}
					stringBuilder.Append("<tr><th colspan='2'></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				}
				else
				{
					stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
				}
				for (int i = 1; i <= _maxNum; i++)
				{
					bool flag5 = _type == "terTimeTable";
					if (flag5)
					{
						bool flag6 = i == num + num2 + 1;
						if (flag6)
						{
							stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
						}
						stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
					}
					else
					{
						bool flag7 = i == num + num2 + 1;
						if (flag7)
						{
							stringBuilder.Append("<tr><td colspan='9' style'height: 50px;'>==午休==</td></tr>");
						}
						stringBuilder.Append("<tr>");
						bool flag8 = num > 0;
						if (flag8)
						{
							bool flag9 = i == 1;
							if (flag9)
							{
								stringBuilder.Append("<td class='type' rowspan='" + num.ToString() + "'>早读</td>");
							}
						}
						bool flag10 = num2 > 0;
						if (flag10)
						{
							bool flag11 = i == num + 1;
							if (flag11)
							{
								stringBuilder.Append("<td class='type' rowspan='" + num2.ToString() + "'>上午</td>");
							}
						}
						bool flag12 = num3 > 0;
						if (flag12)
						{
							bool flag13 = i == num + num2 + 1;
							if (flag13)
							{
								stringBuilder.Append("<td class='type' rowspan='" + num3.ToString() + "'>下午</td>");
							}
						}
						bool flag14 = num4 > 0;
						if (flag14)
						{
							bool flag15 = i == num + num2 + num3 + 1;
							if (flag15)
							{
								stringBuilder.Append("<td class='type' rowspan='" + num4.ToString() + "'>晚自习</td>");
							}
						}
						stringBuilder.Append("<td class='xuhao'>" + i.ToString() + "</td>");
					}
					for (int j = 1; j <= 7; j++)
					{
						DataRow[] array = dtClassTimeTable.Select(string.Concat(new string[]
						{
							"Weekday='",
							j.ToString(),
							"' AND Number='",
							i.ToString(),
							"'"
						}));
						bool flag16 = array.Length != 0;
						if (flag16)
						{
							bool flag17 = _type == "terTimeTable";
							if (flag17)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td class='classid'  style='cursor:pointer'><div>",
									this.GetSubjectName(array[0]["SubjectCode"].ToString(), array[0]["DictText"].ToString(), dtSubject),
									"<br/>",
									array[0]["ClassName"].ToString(),
									"</div></td>"
								}));
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td class='classid'><div>",
									this.GetSubjectName(array[0]["SubjectCode"].ToString(), array[0]["DictText"].ToString(), dtSubject),
									"<br/>",
									this.GetTeacherName(array[0]["SubjectCode"].ToString(), dtCourse),
									"</div></td>"
								}));
							}
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			else
			{
				stringBuilder.Append(this.GetTimeTable());
			}
			this.lalTimeTable.Text = stringBuilder.ToString();
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001D99C File Offset: 0x0001BB9C
		private string GetTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<tr><th></th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr>");
			for (int i = 1; i <= 8; i++)
			{
				stringBuilder.Append("<tr><td class='xuhao'>" + i.ToString() + "</td>");
				for (int j = 1; j <= 7; j++)
				{
					stringBuilder.Append("<td></td>");
				}
				stringBuilder.Append("</tr>");
				bool flag = i == 4;
				if (flag)
				{
					stringBuilder.Append("<tr><td colspan='8' style'height: 50px;'>==午休==</td></tr>");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001DA44 File Offset: 0x0001BC44
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.ddlChilden.SelectedValue);
			if (flag)
			{
				this.BindStudent(this.ddlChilden.SelectedValue);
			}
		}

		// Token: 0x0400035F RID: 863
		private Guid id = Guid.Empty;

		// Token: 0x04000360 RID: 864
		private ECB.PC.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x04000361 RID: 865
		private ECB.PC.BLL.ecb_TimeTable bll_TimeTable = new ECB.PC.BLL.ecb_TimeTable();

		// Token: 0x04000362 RID: 866
		private ECB.PC.Model.JC_ClassInfos modelClass = new ECB.PC.Model.JC_ClassInfos();

		// Token: 0x04000363 RID: 867
		public Guid userId = Guid.Empty;

		// Token: 0x04000364 RID: 868
		protected HtmlForm form1;

		// Token: 0x04000365 RID: 869
		protected Panel pnlSearch;

		// Token: 0x04000366 RID: 870
		protected Area_Basic Area_Basic1;

		// Token: 0x04000367 RID: 871
		protected DropDownList ddlChilden;

		// Token: 0x04000368 RID: 872
		protected Button btnSearch;

		// Token: 0x04000369 RID: 873
		protected Panel pnlTeacherTimeTable;

		// Token: 0x0400036A RID: 874
		protected Label lblTitle;

		// Token: 0x0400036B RID: 875
		protected Literal lalTimeTable;
	}
}
