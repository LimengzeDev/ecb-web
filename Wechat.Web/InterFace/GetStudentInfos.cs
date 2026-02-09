using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200002C RID: 44
	public class GetStudentInfos : IHttpHandler
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x00014740 File Offset: 0x00012940
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				switch (text)
				{
				case "Getinfos":
					context.Response.Write(this.GetStudent(context));
					break;
				case "detailinfo":
					context.Response.Write(this.GetDetailInfo(context));
					break;
				case "GetClass":
					this.GetClassInfo(context);
					break;
				case "getlist":
					context.Response.Write(this.GetStudentList(context));
					break;
				case "GetTerm":
					this.GetTermList(context);
					break;
				case "GetGrade":
					this.GetGradeList(context);
					break;
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00014884 File Offset: 0x00012A84
		private string GetStudent(HttpContext context)
		{
			string where = this.GetWhere(context);
			int pageSize = 10;
			int pageIndex = int.Parse(context.Request["currentPage"]);
			DataTable value = GetRecordByPageOrder.GetList("JC_StudentInfos a left join JC_GradeInfos b on a.GradeId=b.ID left join JC_ClassInfos c on a.ClassId=c.ID", pageSize, pageIndex, "a.ID,a.StudentName,a.StudentCode,a.Sex,b.GradeName,c.ClassName", where, "a.StudentName", null).Tables[0];
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000148E4 File Offset: 0x00012AE4
		private string GetDetailInfo(HttpContext context)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			YunEdu.BLL.JC_FamilyInfos jc_FamilyInfos = new YunEdu.BLL.JC_FamilyInfos();
			DataTable dict = site_Dictionary.GetList("DictTypeId in (33,62)").Tables[0];
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (array == null)
			{
				throw new Exception("登录超时，重新登录！");
			}
			string g = context.Request["id"];
			this.modelStudent = this.bllStudent.GetModel(new Guid(g));
			string text = "";
			bool flag;
			if (this.modelStudent != null)
			{
				Guid gradeID = this.modelStudent.GradeID;
				flag = (1 == 0);
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				YunEdu.Model.JC_GradeInfos model = jc_GradeInfos.GetModel(this.modelStudent.GradeID);
				if (model != null)
				{
					text = model.GradeName;
				}
			}
			string text2 = "";
			bool flag2;
			if (this.modelStudent != null)
			{
				Guid classID = this.modelStudent.ClassID;
				flag2 = (1 == 0);
			}
			else
			{
				flag2 = true;
			}
			if (!flag2)
			{
				YunEdu.Model.JC_ClassInfos model2 = jc_ClassInfos.GetModel(this.modelStudent.ClassID);
				if (model2 != null)
				{
					text2 = model2.ClassName;
				}
			}
			DataTable dataTable = jc_FamilyInfos.GetList(string.Format("StudentId='{0}' and UserId is not NULL", this.modelStudent.ID)).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			if (this.modelStudent != null)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"\"姓名\":\"",
					this.modelStudent.StudentName,
					"\",\"性别\":\"",
					(this.modelStudent.Sex == "2") ? "女" : "男",
					"\",\"籍贯\":\"",
					this.modelStudent.Native,
					"\",\"户口所在地\":\"",
					this.modelStudent.RegisteredPlace,
					"\",\"政治面貌\":\"",
					this.TranslateCode(dict, "33", this.modelStudent.PoliticsCode),
					"\",\"入学年月\":\"",
					(this.modelStudent.ToSchoolYear == null) ? "" : this.modelStudent.ToSchoolYear.Value.ToString("yyyy-MM-dd"),
					"\",\"就读方式\":\"",
					this.TranslateCode(dict, "62", this.modelStudent.AttendSchoolCode),
					"\",\"现住址\":\"",
					this.modelStudent.CurrentAddress,
					"\",\"年级\":\"",
					text,
					"\",\"班级\":\"",
					text2,
					"\""
				}));
				if (!array.Contains(7.ToString()))
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text3 = "家长";
						if (dataRow["RelationInfo"] != DBNull.Value && dataRow["RelationInfo"].ToString() != "")
						{
							text3 = dataRow["RelationInfo"].ToString();
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							",\"",
							text3,
							"\":\"",
							dataRow["Name"],
							"\",\"电话\":\"",
							dataRow["TelPhone"],
							"\""
						}));
					}
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00014D80 File Offset: 0x00012F80
		private void GetTermList(HttpContext context)
		{
			string str = context.Request["ColumnId"];
			string fldName = "ID,TermName";
			string strWhere = "SchoolColumnId=" + str;
			DataSet listByVW = GetRecordByPageOrder.GetListByVW("JC_TermInfos", 0, fldName, strWhere, "EndDate desc", null);
			string s = JsonConvert.SerializeObject(listByVW);
			context.Response.Write(s);
			context.Response.End();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00014DE8 File Offset: 0x00012FE8
		private void GetGradeList(HttpContext context)
		{
			string text = context.Request["SchoolId"];
			string fldName = "ID,GradeName";
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			string teacherNo = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_Subjects jc_Subjects = new YunEdu.BLL.JC_Subjects();
			DataSet value = null;
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					if (array.Contains(4.ToString()))
					{
						value = jc_GradeInfos.GetGradeBySchoolId(text);
					}
					else
					{
						value = jc_Subjects.GetTeachGrade(int.Parse(text), teacherNo);
					}
				}
				else if (array.Contains(8.ToString()))
				{
					string text2 = this.ac.UserName;
					text2 = text2.Substring(0, text2.Length - 1);
					this.modelStudent = this.bllStudent.GetModelByUserName(text2);
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						value = GetRecordByPageOrder.GetListByVW("JC_GradeInfos", 0, fldName, "ID='" + this.modelStudent.GradeID + "'", "OrderId", null);
					}
				}
				else
				{
					value = jc_GradeInfos.GetGradeBySchoolId(text);
				}
				string s = JsonConvert.SerializeObject(value);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0001507C File Offset: 0x0001327C
		private void GetClassInfo(HttpContext context)
		{
			string text = context.Request["GradeId"];
			DataSet dataSet = new DataSet();
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(6.ToString()))
				{
					string str = "";
					if (!string.IsNullOrEmpty(text))
					{
						str = string.Format("and a.GradeId='{0}'", text);
					}
					dataSet = GetRecordByPageOrder.GetListByVW(string.Format("JC_Subjects a join JC_ClassInfos b on a.ClassID=b.ID and a.TeacherNo='{0}'", this.ac.UserName) + str, 0, "DISTINCT b.ID,b.ClassName,b.OrderId", "", "b.OrderId ", null);
				}
				else if (array.Contains(8.ToString()))
				{
					Guid empty = Guid.Empty;
					Guid.TryParse(context.Request.Form["childid"], out empty);
					this.modelStudent = this.bllStudent.GetModel(empty);
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else if (array.Contains(7.ToString()))
				{
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.ac.UserId));
					if (this.modelStudent != null)
					{
						dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "ID='" + this.modelStudent.ClassID + "'", "OrderId", null);
					}
				}
				else
				{
					dataSet = GetRecordByPageOrder.GetListByVW("JC_ClassInfos", 0, "ID,ClassName", "GradeId='" + text + "'", "OrderId", null);
				}
				string s = JsonConvert.SerializeObject(dataSet.Tables[0]);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0001532C File Offset: 0x0001352C
		private string GetStudentList(HttpContext context)
		{
			string result;
			if (!string.IsNullOrEmpty(context.Request["classid"]))
			{
				string arg = context.Request["classid"];
				DataTable value = GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 0, "ID,StudentName,Photo", string.Format("ClassID='{0}'", arg), "StudentName", null).Tables[0];
				result = JsonConvert.SerializeObject(value);
			}
			else
			{
				result = "[]";
			}
			return result;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000153A8 File Offset: 0x000135A8
		private string TranslateCode(DataTable dict, string typeId, object code)
		{
			string result = string.Empty;
			if (code != null)
			{
				dict.DefaultView.RowFilter = string.Format("DictTypeId={0} and DictValue='{1}'", typeId, code.ToString());
				if (dict.DefaultView.Count > 0)
				{
					result = dict.DefaultView.ToTable().Rows[0]["DictText"].ToString();
				}
			}
			return result;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00015428 File Offset: 0x00013628
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (!string.IsNullOrEmpty(context.Request.Form["gradeId"]))
			{
				text = text + " and a.GradeId='" + context.Request.Form["gradeId"] + "'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["classId"]))
			{
				text = text + " and a.ClassID='" + context.Request.Form["classId"] + "'";
			}
			if (!string.IsNullOrEmpty(context.Request.Form["keyword"]))
			{
				text = text + " and a.StudentName like'%" + context.Request.Form["keyword"] + "%'";
			}
			return text;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00015514 File Offset: 0x00013714
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000CC RID: 204
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x040000CD RID: 205
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000CE RID: 206
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x040000CF RID: 207
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x040000D0 RID: 208
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
