using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BF RID: 191
	public class GetSchoolHandler : IHttpHandler
	{
		// Token: 0x06000530 RID: 1328 RVA: 0x0006CE04 File Offset: 0x0006B004
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string key;
			switch (key = context.Request["type"])
			{
			case "City":
				context.Response.Write(this.GetCity());
				return;
			case "County":
				context.Response.Write(this.GetCountyORSchool(context.Request["ID"], false));
				return;
			case "School":
				context.Response.Write(this.GetCountyORSchool(context.Request["ID"], false));
				return;
			case "ChildSchool":
				context.Response.Write(this.GetCountyORSchool(context.Request["ID"], true));
				return;
			case "Term":
				context.Response.Write(this.GetTerm(context.Request["ID"]));
				return;
			case "Grade":
				context.Response.Write(this.GetGrade(context.Request["ID"]));
				return;
			case "Class":
				context.Response.Write(this.GetClass(context.Request["ID"]));
				return;
			case "CurrentTerm":
				context.Response.Write(this.GetCurrentTerm(context.Request["ID"]));
				return;
			case "Subject":
				context.Response.Write(this.GetSubject(context.Request["ID"]));
				return;
			case "ElectiveCourses":
				context.Response.Write(this.GetElectiveCourses(context.Request["ID"], context.Request["ClassID"]));
				return;
			case "SchoolStudent":
				context.Response.Write(this.GetSchoolStudent(context.Request["ID"]));
				return;
			case "TeacherClass":
				context.Response.Write(this.GetTeacherClass(context));
				break;

				return;
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0006D0CC File Offset: 0x0006B2CC
		public string GetCity()
		{
			DataSet list = new YunEdu.BLL.BM_Areas().GetList("parentId=1 and IsDelete=0 and IsSub=0 order by ColumnOrder");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"ID\":\"",
					dataRow["ColumnID"],
					"\",\"Name\":\"",
					dataRow["AreaName"],
					"\""
				}));
				stringBuilder.Append("},");
			}
			if (list.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0006D1F8 File Offset: 0x0006B3F8
		public string GetCountyORSchool(string str, bool isChildSchool)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(str))
			{
				if (isChildSchool)
				{
					YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(str));
					if (model != null)
					{
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							model.ColumnID,
							"\",\"Name\":\"",
							model.AreaName,
							"\""
						}));
						stringBuilder.Append("},");
					}
				}
				DataSet list = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 AND ParentID=" + str + " and IsSub=0 order by ColumnOrder");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ColumnID"],
						"\",\"Name\":\"",
						dataRow["AreaName"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0006D3B8 File Offset: 0x0006B5B8
		public string GetGrade(string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(str))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(str));
				DataSet list = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new object[]
				{
					"SchoolColumnId=",
					model.SchoolColumnId,
					" and SchoolYear='",
					model.SchoolYear,
					"' order by OrderId,GradeName DESC"
				}));
				stringBuilder.Append("[");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ID"],
						"\",\"Name\":\"",
						dataRow["GradeName"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0006D544 File Offset: 0x0006B744
		public string GetClass(string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(str))
			{
				DataSet list = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + str + "'", "*", "OrderId");
				stringBuilder.Append("[");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ID"],
						"\",\"Name\":\"",
						dataRow["ClassName"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0006D690 File Offset: 0x0006B890
		public string GetTerm(string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(str))
			{
				DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("SchoolColumnId='" + str + "' order by beginDate desc");
				stringBuilder.Append("[");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ID"],
						"\",\"Name\":\"[",
						dataRow["SchoolYear"],
						"]",
						dataRow["TermName"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0006D7F0 File Offset: 0x0006B9F0
		public string GetSubject(string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(str))
			{
				DataSet subjectByClassID = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByClassID(str, "DictText,DictValue", false);
				stringBuilder.Append("[");
				foreach (object obj in subjectByClassID.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["DictValue"],
						"\",\"Name\":\"",
						dataRow["DictText"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (subjectByClassID.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0006D92C File Offset: 0x0006BB2C
		public string GetElectiveCourses(string gradeId, string classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(gradeId) && !string.IsNullOrEmpty(classId))
			{
				YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(classId));
				if (model != null)
				{
					gradeId = model.GradeId.ToString();
				}
			}
			if (!string.IsNullOrEmpty(gradeId))
			{
				DataSet list = new YunEdu.BLL.JC_ElectiveCourses().GetList("GradeId like '%" + gradeId + "%'");
				stringBuilder.Append("[");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ID"],
						"\",\"Name\":\"",
						dataRow["CourseName"],
						"\",\"Time\":\"",
						dataRow["CourseTime"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0006DACC File Offset: 0x0006BCCC
		public string GetSchoolStudent(string classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			DataSet list = jc_StudentInfos.GetList(string.Format("ClassID='{0}'", classId));
			stringBuilder.Append("[");
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"ID\":\"",
					dataRow["ID"],
					"\",\"Name\":\"",
					dataRow["StudentName"],
					"\""
				}));
				stringBuilder.Append("},");
			}
			if (list.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0006DC04 File Offset: 0x0006BE04
		public string GetCurrentTerm(string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(str))
			{
				DataSet list = new YunEdu.BLL.JC_TermInfos().GetList("SchoolColumnId=" + str + " and IsCurrentTerm='True'");
				if (list.Tables[0].Rows.Count > 0)
				{
					stringBuilder.Append(list.Tables[0].Rows[0]["ID"]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0006DC84 File Offset: 0x0006BE84
		public string GetTeacherClass(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (array != null && array.Contains(6.ToString()))
			{
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(adminCommonJC.UserId));
				if (modelByUserId != null)
				{
					DataSet teachClass = new YunEdu.BLL.JC_Subjects().GetTeachClass(modelByUserId.ColumnId, modelByUserId.UserNo, "");
					stringBuilder.Append(JsonConvert.SerializeObject(teachClass.Tables[0]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0006DD55 File Offset: 0x0006BF55
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
