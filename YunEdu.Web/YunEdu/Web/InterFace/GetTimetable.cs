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

namespace YunEdu.Web.InterFace
{
	// Token: 0x0200020C RID: 524
	public class GetTimetable : IHttpHandler
	{
		// Token: 0x06000F54 RID: 3924 RVA: 0x001422EC File Offset: 0x001404EC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string key;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (key = context.Request["type"]) != null)
			{
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f48-1 == null)
				{
					<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f48-1 = new Dictionary<string, int>(11)
					{
						{
							"GetTimetable",
							0
						},
						{
							"GetTimetableInfos",
							1
						},
						{
							"City",
							2
						},
						{
							"County",
							3
						},
						{
							"School",
							4
						},
						{
							"Term",
							5
						},
						{
							"Grade",
							6
						},
						{
							"Class",
							7
						},
						{
							"ClassProp",
							8
						},
						{
							"userrole",
							9
						},
						{
							"GetTimetableTeacher",
							10
						}
					};
				}
				int num;
				if (<PrivateImplementationDetails>{124AE444-1146-4B00-AC3A-E07DABCFDF45}.$$method0x6000f48-1.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						if (this.aj.RoleLevel.Contains(8.ToString()))
						{
							context.Response.Write(this.GetChildTimeTable());
							return;
						}
						if (this.aj.RoleLevel.Contains(7.ToString()))
						{
							context.Response.Write(this.GetStudentTimetable());
							return;
						}
						break;
					case 1:
						context.Response.Write(this.GetTimetableInfos(context));
						return;
					case 2:
						context.Response.Write(this.GetColumnID("1", false));
						return;
					case 3:
						context.Response.Write(this.GetColumnID(context.Request["parentId"], false));
						return;
					case 4:
						context.Response.Write(this.GetColumnID(context.Request["parentId"], true));
						return;
					case 5:
						context.Response.Write(this.GetTerm(context.Request["parentId"]));
						return;
					case 6:
						context.Response.Write(this.GetGrade(context.Request["parentId"]));
						return;
					case 7:
						context.Response.Write(this.GetClass(context.Request["parentId"]));
						return;
					case 8:
						context.Response.Write(this.GetClassProp());
						return;
					case 9:
						context.Response.Write(this.Getparameter());
						return;
					case 10:
						context.Response.Write(this.GetTimetableTeacher());
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0014258C File Offset: 0x0014078C
		private string GetTimetableInfos(HttpContext context)
		{
			if (context.Request["classid"] != null && !string.IsNullOrEmpty(context.Request["classid"]))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(context.Request["classid"]));
				return string.Concat(new string[]
				{
					"{\"title\":\"",
					(model != null) ? model.ClassName : "",
					"班级课程表\",\"rows\":",
					JsonConvert.SerializeObject(this.bllTimetable.GetTimetableInfos((model != null) ? model.ID.ToString() : "").Tables[0]),
					"}"
				});
			}
			return string.Empty;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00142664 File Offset: 0x00140864
		private string GetChildTimeTable()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string str = "[]";
			YunEdu.Model.JC_FamilyInfos modelByUserId = new YunEdu.BLL.JC_FamilyInfos().GetModelByUserId(this.aj.UserId);
			if (modelByUserId != null)
			{
				YunEdu.Model.JC_TermInfos jc_TermInfos = this.aj.ModelTermInfos(modelByUserId.ColumnID.ToString());
				if (jc_TermInfos != null)
				{
					str = JsonConvert.SerializeObject(this.bllTimetable.GetTimetableByStudent(modelByUserId.StudentId, jc_TermInfos.ID));
				}
			}
			stringBuilder.Append("{\"title\":\"孩子的课程表\",\"rows\":" + str + "}");
			return stringBuilder.ToString();
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x001426F4 File Offset: 0x001408F4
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

		// Token: 0x06000F58 RID: 3928 RVA: 0x00142778 File Offset: 0x00140978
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

		// Token: 0x06000F59 RID: 3929 RVA: 0x001429E8 File Offset: 0x00140BE8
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

		// Token: 0x06000F5A RID: 3930 RVA: 0x00142A54 File Offset: 0x00140C54
		private string GetTerm(string schoolId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_TermInfos", "ID,'[' + SchoolYear + ']' + TermName Name", "SchoolColumnId='" + schoolId + "' order by beginDate desc", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00142A94 File Offset: 0x00140C94
		private string GetGrade(string schoolId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_GradeInfos INNER JOIN JC_TermInfos ON JC_GradeInfos.SchoolColumnId=JC_TermInfos.SchoolColumnId AND JC_GradeInfos.SchoolYear=JC_TermInfos.SchoolYear AND JC_TermInfos.IsCurrentTerm=1", "JC_GradeInfos.ID,JC_GradeInfos.GradeName Name", "JC_TermInfos.SchoolColumnId=" + schoolId + " order by OrderId", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00142AD4 File Offset: 0x00140CD4
		private string GetClass(string gradeId)
		{
			DataSet model = GetRecordByPageOrder.GetModel("JC_ClassInfos", "ID,ClassName Name", "GradeId='" + gradeId + "'", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00142B14 File Offset: 0x00140D14
		private string GetClassProp()
		{
			DataSet model = GetRecordByPageOrder.GetModel("Site_Dictionary", "DictValue ID,DictText Name", "DictTypeId=48 order by DictValue desc", null);
			return JsonConvert.SerializeObject(model.Tables[0]);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00142B48 File Offset: 0x00140D48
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00142BA4 File Offset: 0x00140DA4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F70 RID: 8048
		private YunEdu.Model.JC_Timetable modelTimetable = new YunEdu.Model.JC_Timetable();

		// Token: 0x04001F71 RID: 8049
		private YunEdu.BLL.JC_Timetable bllTimetable = new YunEdu.BLL.JC_Timetable();

		// Token: 0x04001F72 RID: 8050
		private AdminCommonJC aj = new AdminCommonJC();
	}
}
