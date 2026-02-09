using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Interface.BP
{
	// Token: 0x02000004 RID: 4
	public class QueryData : IHttpHandler
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002060 File Offset: 0x00000260
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getClassInfo"))
				{
					if (!(text2 == "getUserInfo"))
					{
						if (!(text2 == "getSchoolNotes"))
						{
							if (!(text2 == "getSchoolNotesInfo"))
							{
								if (!(text2 == "getSubjectInfoByClassId"))
								{
									if (text2 == "getStudentInfoByClassId")
									{
										this.getStudentInfoByClassId(context);
									}
								}
								else
								{
									this.getSubjectInfoByClassId(context);
								}
							}
							else
							{
								this.getSchoolNotesInfo(context);
							}
						}
						else
						{
							this.getSchoolNotes(context);
						}
					}
					else
					{
						this.getUserInfo(context);
					}
				}
				else
				{
					this.getClassInfo(context);
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000212C File Offset: 0x0000032C
		private void getClassInfo(HttpContext context)
		{
			ClassInfo classInfo = new ClassInfo();
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					classInfo.className = this.model_ClassInfos.ClassName;
					classInfo.classLogo = "";
					classInfo.headTeacherName = this.model_ClassInfos.HeadTeacherName;
					classInfo.headTeacherNo = this.model_ClassInfos.TeacherNo;
					classInfo.classCount = this.bll_Student.GetRecordCount("ClassId='" + this.model_ClassInfos.ID + "'");
					classInfo.classDeclaration = "";
					actionResult.data = classInfo;
					actionResult.code = "true";
				}
				else
				{
					actionResult.code = "false";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002254 File Offset: 0x00000454
		private void getUserInfo(HttpContext context)
		{
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_User = this.bll_User.GetModelByUserNo(text);
			}
			if (this.model_User != null)
			{
				actionResult.data = this.model_User;
				actionResult.code = "true";
			}
			else
			{
				actionResult.code = "false";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000022E8 File Offset: 0x000004E8
		private void getSchoolNotes(HttpContext context)
		{
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["pageCount"];
			Guid guid;
			int top;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid) && !string.IsNullOrEmpty(text2) && int.TryParse(text2, out top))
			{
				DataTable dataTable = this.bll_SchoolNotes.GetList(top, "SchoolColumnID = (SELECT SchoolId FROM dbo.JC_ClassInfos WHERE id='" + text + "')", " NoteDate DESC").Tables[0];
				actionResult.data = dataTable;
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					actionResult.code = "true";
				}
				else
				{
					actionResult.code = "false";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000023E4 File Offset: 0x000005E4
		private void getSchoolNotesInfo(HttpContext context)
		{
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			string text = context.Request.QueryString["id"];
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_SchoolNotes = this.bll_SchoolNotes.GetModel(id);
				actionResult.data = this.model_SchoolNotes;
				if (this.model_SchoolNotes != null)
				{
					actionResult.code = "true";
				}
				else
				{
					actionResult.code = "false";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002488 File Offset: 0x00000688
		private void getSubjectInfoByClassId(HttpContext context)
		{
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			List<Timetable> list = new List<Timetable>();
			Timetable timetable = new Timetable();
			string text = context.Request.QueryString["id"];
			Guid guid = Guid.Empty;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					guid = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId)).ID;
					int num = Convert.ToInt32(DateTime.Now.DayOfWeek);
					DataTable dataTable = this.bll_TimeTable.GetList(string.Concat(new object[]
					{
						"ClassID='",
						this.model_ClassInfos.ID,
						"' AND TermID='",
						guid,
						"' AND Weekday=",
						num
					})).Tables[0];
					DataTable dataTable2 = this.bll_TimeTableConfig.GetList(0, string.Concat(new object[]
					{
						"GradeId='",
						this.model_ClassInfos.GradeId,
						"' AND TermID='",
						guid,
						"' AND Weekday=",
						num,
						" "
					}), "Number").Tables[0];
					int num2 = 1;
					if (dataTable.Rows.Count > 0 && dataTable != null)
					{
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataTable dataTable3 = this.bll_Dictionary.GetList("DictTypeId=28 AND DictValue =" + dataTable.Rows[0]["class" + num2]).Tables[0];
							if (dataTable3.Rows.Count > 0 && dataTable3 != null)
							{
								timetable.subjectName = dataTable3.Rows[0]["DictText"].ToString();
							}
							DataTable dataTable4 = this.bll_Subject.GetList(string.Concat(new object[]
							{
								"TermID='",
								guid,
								"' AND ClassID='",
								this.model_ClassInfos.ID,
								"' AND SubjectCode='",
								dataTable.Rows[0]["class" + num2],
								"' AND StatusCode=1"
							})).Tables[0];
							if (dataTable4.Rows.Count > 0 && dataTable4 != null)
							{
								timetable.teacherName = dataTable4.Rows[0]["TName"].ToString();
							}
							timetable.startTime = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
							timetable.endTime = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
							list.Add(timetable);
							num2++;
						}
					}
					actionResult.data = list;
					if (list.Count > 0)
					{
						actionResult.code = "true";
					}
					else
					{
						actionResult.code = "false";
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000028D0 File Offset: 0x00000AD0
		private void getStudentInfoByClassId(HttpContext context)
		{
			QueryData.ActionResult actionResult = new QueryData.ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				DataTable data = this.bll_Student.GetList("ClassId='" + text + "'").Tables[0];
				actionResult.data = data;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000295C File Offset: 0x00000B5C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400000B RID: 11
		private YunEdu.BLL.JC_ClassInfos bll_ClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400000C RID: 12
		private YunEdu.Model.JC_ClassInfos model_ClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400000D RID: 13
		private YunEdu.BLL.JC_StudentInfos bll_Student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400000E RID: 14
		private YunEdu.BLL.JC_SchoolNotes bll_SchoolNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x0400000F RID: 15
		private YunEdu.Model.JC_SchoolNotes model_SchoolNotes = new YunEdu.Model.JC_SchoolNotes();

		// Token: 0x04000010 RID: 16
		private YunEdu.BLL.UserInfos bll_User = new YunEdu.BLL.UserInfos();

		// Token: 0x04000011 RID: 17
		private YunEdu.Model.UserInfos model_User = new YunEdu.Model.UserInfos();

		// Token: 0x04000012 RID: 18
		private YunEdu.BLL.JC_TimetableConfig bll_TimeTableConfig = new YunEdu.BLL.JC_TimetableConfig();

		// Token: 0x04000013 RID: 19
		private YunEdu.BLL.JC_Timetable bll_TimeTable = new YunEdu.BLL.JC_Timetable();

		// Token: 0x04000014 RID: 20
		private YunEdu.BLL.JC_Subjects bll_Subject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000015 RID: 21
		private YunEdu.BLL.Site_Dictionary bll_Dictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x02000005 RID: 5
		public class ActionResult
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600000C RID: 12 RVA: 0x00002A00 File Offset: 0x00000C00
			// (set) Token: 0x0600000D RID: 13 RVA: 0x00002A17 File Offset: 0x00000C17
			public string code { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600000E RID: 14 RVA: 0x00002A20 File Offset: 0x00000C20
			// (set) Token: 0x0600000F RID: 15 RVA: 0x00002A37 File Offset: 0x00000C37
			public string msg { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000010 RID: 16 RVA: 0x00002A40 File Offset: 0x00000C40
			// (set) Token: 0x06000011 RID: 17 RVA: 0x00002A57 File Offset: 0x00000C57
			public string detail_code { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000012 RID: 18 RVA: 0x00002A60 File Offset: 0x00000C60
			// (set) Token: 0x06000013 RID: 19 RVA: 0x00002A77 File Offset: 0x00000C77
			public object data { get; set; }
		}
	}
}
