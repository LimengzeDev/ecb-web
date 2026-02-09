using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000035 RID: 53
	public class GetTimetable : IHttpHandler
	{
		// Token: 0x06000127 RID: 295 RVA: 0x0001A08C File Offset: 0x0001828C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "GetTimetable":
				{
					IEnumerable<string> roleLevel = this.aj.RoleLevel;
					int num = 8;
					if (roleLevel.Contains(num.ToString()))
					{
						context.Response.Write(this.GetChildTimeTable(context));
					}
					else
					{
						IEnumerable<string> roleLevel2 = this.aj.RoleLevel;
						num = 7;
						if (roleLevel2.Contains(num.ToString()))
						{
							context.Response.Write(this.GetStudentTimetable());
						}
					}
					break;
				}
				case "GetTimetableInfos":
					context.Response.Write(this.GetTimetableInfos(context));
					break;
				case "City":
					context.Response.Write(this.GetColumnID("1", false));
					break;
				case "County":
					context.Response.Write(this.GetColumnID(context.Request["parentId"], false));
					break;
				case "School":
					context.Response.Write(this.GetColumnID(context.Request["parentId"], true));
					break;
				case "Term":
					context.Response.Write(this.GetTerm(context.Request["parentId"]));
					break;
				case "Grade":
					context.Response.Write(this.GetGrade(context.Request["parentId"]));
					break;
				case "Class":
					context.Response.Write(this.GetClass(context.Request["parentId"]));
					break;
				case "ClassProp":
					context.Response.Write(this.GetClassProp());
					break;
				case "userrole":
					context.Response.Write(this.Getparameter());
					break;
				case "GetTimetableTeacher":
					context.Response.Write(this.GetTimetableTeacher());
					break;
				}
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001A36C File Offset: 0x0001856C
		private string GetTimetableInfos(HttpContext context)
		{
			string result;
			if (context.Request["classid"] != null && !string.IsNullOrEmpty(context.Request["classid"]))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(context.Request["classid"]));
				result = string.Concat(new string[]
				{
					"{\"title\":\"",
					(model != null) ? model.ClassName : "",
					"班级课程表\",\"rows\":",
					JsonConvert.SerializeObject(this.bllTimetable.GetTimetableInfos((model != null) ? model.ID.ToString() : "").Tables[0]),
					"}"
				});
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001A454 File Offset: 0x00018654
		private string GetChildTimeTable(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = "[]";
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.Form["childid"], out empty);
			YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(empty);
			if (model != null)
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = this.aj.ModelTermInfos(model.ColumnId.ToString());
				if (jc_TermInfos != null)
				{
					str = JsonConvert.SerializeObject(this.bllTimetable.GetTimetableByStudent(model.ID, jc_TermInfos.ID));
				}
			}
			stringBuilder.Append("{\"title\":\"孩子的课程表\",\"rows\":" + str + "}");
			return stringBuilder.ToString();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001A51C File Offset: 0x0001871C
		private string GetStudentTimetable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = "[]";
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.aj.ModelTermInfos(this.aj.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				str = JsonConvert.SerializeObject(this.bllTimetable.GetTimetableByStudent(new Guid(this.aj.UserId), jc_TermInfos.ID));
			}
			stringBuilder.Append("{\"title\":\"我的课程表\",\"rows\":" + str + "}");
			return stringBuilder.ToString();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0001A5B0 File Offset: 0x000187B0
		private string GetTimetableTeacher()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.aj.ModelTermInfos(this.aj.modelAreaUser.ColumnID.ToString());
			Guid termID = Guid.Empty;
			if (jc_TermInfos != null)
			{
				termID = jc_TermInfos.ID;
			}
			DataTable teacherTimetable = new YunEdu.BLL.JC_TeacherTimetable().GetTeacherTimetable(termID, this.aj.UserName);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<table class=\"table table-bordered\" cellspacing=\"1\" cellpadding=\"3\">");
			stringBuilder.AppendLine("<thead><tr><th colspan=\"2\">节次\\星期</th><th>星期一</th><th>星期二</th><th>星期三</th><th>星期四</th><th>星期五</th><th>星期六</th><th>星期日</th></tr></thead>");
			for (int i = 0; i < 13; i++)
			{
				stringBuilder.Append("<tr>");
				int num = i;
				switch (num)
				{
				case 0:
					stringBuilder.Append("<th>早读</th>");
					break;
				case 1:
					stringBuilder.Append("<th rowspan=\"4\">上午</th>");
					break;
				default:
					if (num != 5)
					{
						switch (num)
						{
						case 9:
							stringBuilder.Append("<th>晚读</th>");
							break;
						case 10:
							stringBuilder.Append("<th rowspan=\"3\">晚自习</th>");
							break;
						}
					}
					else
					{
						stringBuilder.Append("<th rowspan=\"4\">下午</th>");
					}
					break;
				}
				stringBuilder.Append("<th>" + i + "</th>");
				for (int j = 1; j <= 7; j++)
				{
					DataRow[] array = teacherTimetable.Select(string.Concat(new object[]
					{
						"Class=",
						i,
						" AND Weekday=",
						j
					}));
					if (array.Length > 0)
					{
						stringBuilder.Append("<td" + (bool.Parse(array[0]["IsMajor"].ToString()) ? "" : " style=\"color:blue;\"") + ">");
						foreach (DataRow dataRow in array)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								dataRow["ClassName"],
								"&nbsp;",
								dataRow["SubjectName"],
								"、"
							}));
						}
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
						stringBuilder.AppendLine("</td>");
					}
					else
					{
						stringBuilder.Append("<td></td>");
					}
				}
				stringBuilder.AppendLine("</tr>");
			}
			stringBuilder.AppendLine("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0001A85C File Offset: 0x00018A5C
		private string GetColumnID(string parentId = "1", bool isSchool = false)
		{
			DataSet dataSet = new DataSet();
			if (isSchool)
			{
				dataSet = GetRecordByPageOrder.GetModel("BM_Areas", "ColumnID ID,AreaName Name", "IsDelete=0 AND ColumnPath like '%|" + parentId + "|%' and IsSub=0 order by ColumnOrder", null);
			}
			else
			{
				dataSet = GetRecordByPageOrder.GetModel("BM_Areas", "ColumnID ID,AreaName Name", "IsDelete=0 AND ParentID=" + parentId + " and IsSub=0 order by ColumnOrder", null);
			}
			return JsonConvert.SerializeObject(dataSet.Tables[0]);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0001A8D8 File Offset: 0x00018AD8
		private string GetTerm(string schoolId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_TermInfos", "ID,'[' + SchoolYear + ']' + TermName Name", "SchoolColumnId='" + schoolId + "' order by beginDate desc", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0001A91C File Offset: 0x00018B1C
		private string GetGrade(string schoolId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_GradeInfos INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1", "JC_GradeInfos.ID,JC_GradeInfos.GradeName Name", "JC_TermInfos.SchoolColumnId=" + schoolId + " order by OrderId", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001A960 File Offset: 0x00018B60
		private string GetClass(string gradeId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ID,ClassName Name", "GradeId='" + gradeId + "'", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0001A9A4 File Offset: 0x00018BA4
		private string GetClassProp()
		{
			DataSet model = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictValue ID,DictText Name", "DictTypeId=48 order by DictValue desc", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0001A9E0 File Offset: 0x00018BE0
		private string Getparameter()
		{
			string result;
			try
			{
				result = "{\"path\":\"" + this.aj.modelAreaUser.ColumnPath + "\"}";
			}
			catch (Exception ex)
			{
				result = "{\"error\":\"" + ex.Message + "\"}";
			}
			return result;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0001AA40 File Offset: 0x00018C40
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000ED RID: 237
		private YunEdu.Model.JC_Timetable modelTimetable = new YunEdu.Model.JC_Timetable();

		// Token: 0x040000EE RID: 238
		private YunEdu.BLL.JC_Timetable bllTimetable = new YunEdu.BLL.JC_Timetable();

		// Token: 0x040000EF RID: 239
		private AdminCommonJC aj = new AdminCommonJC();
	}
}
