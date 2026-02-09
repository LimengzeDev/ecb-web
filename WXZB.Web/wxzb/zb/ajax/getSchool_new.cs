using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x02000054 RID: 84
	public class getSchool_new : IHttpHandler
	{
		// Token: 0x060001F3 RID: 499 RVA: 0x00023738 File Offset: 0x00021938
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string text = context.Request["type"];
			if (text != null)
			{
				if (!(text == "County"))
				{
					if (!(text == "School"))
					{
						if (!(text == "ChildSchool"))
						{
							if (!(text == "Term"))
							{
								if (!(text == "Grade"))
								{
									if (text == "Class")
									{
										context.Response.Write(this.GetClass(context.Request["gradeId"], context));
									}
								}
								else
								{
									context.Response.Write(this.GetGradeBySchoolId(context.Request["schoolId"], context));
								}
							}
							else
							{
								context.Response.Write(this.GetTerm(context.Request["schoolId"]));
							}
						}
						else
						{
							context.Response.Write(this.GetCountyORSchool(context.Request["ID"], true));
						}
					}
					else
					{
						context.Response.Write(this.GetCountyORSchool(context.Request["ID"], false));
					}
				}
				else
				{
					context.Response.Write(this.GetCountyORSchool(context.Request["ID"], false));
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000238C4 File Offset: 0x00021AC4
		public string GetCountyORSchool(string str, bool isChildSchool)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(str))
			{
				if (isChildSchool)
				{
					this.modelBM_Areas = this.bllBM_Areas.GetModel(int.Parse(str));
					if (this.modelBM_Areas != null)
					{
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							this.modelBM_Areas.ColumnID,
							"\",\"Name\":\"",
							this.modelBM_Areas.AreaName,
							"\""
						}));
						stringBuilder.Append("},");
					}
				}
				DataSet list = this.bllBM_Areas.GetList("IsDelete=0 AND ParentID=" + str + " and IsSub=0 order by ColumnOrder");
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

		// Token: 0x060001F5 RID: 501 RVA: 0x00023AD8 File Offset: 0x00021CD8
		public string GetGradeBySchoolId(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					if (this.adminCommonJC.RoleLevel.Contains(4.ToString()) || this.adminCommonJC.RoleLevel.Contains(3.ToString()) || this.adminCommonJC.RoleLevel.Contains(2.ToString()) || this.adminCommonJC.RoleLevel.Contains(1.ToString()))
					{
						string text = "SchoolColumnId=" + id;
						DataSet currentTerm = this.bllTerm.GetCurrentTerm(id);
						if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
						{
							text = text + " and SchoolYear='" + currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString() + "'";
						}
						DataTable dataTable = this.bllGrade.GetList(0, text, "OrderId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow[0],
									"\",\"GradeName\":\"",
									dataRow[2],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(6.ToString()))
					{
						DataSet teachGrade = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(id), DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value));
						if (teachGrade != null && teachGrade.Tables.Count > 0 && teachGrade.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in teachGrade.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow["ID"],
									"\",\"GradeName\":\"",
									dataRow["GradeName"],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(8.ToString()))
					{
						string text2 = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
						text2 = text2.Substring(0, text2.Length - 1);
						this.modelStudent = this.bllStudent.GetModelByUserName(text2);
						if (this.modelStudent != null)
						{
							this.modelGrade = this.bllGrade.GetModel(this.modelStudent.GradeID);
							if (this.modelGrade != null)
							{
								return string.Concat(new object[]
								{
									"[{\"ID\":\"",
									this.modelStudent.GradeID,
									"\",\"GradeName\":\"",
									this.modelGrade.GradeName,
									"\"}]"
								});
							}
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(7.ToString()))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value)));
						if (this.modelStudent != null)
						{
							this.modelGrade = this.bllGrade.GetModel(this.modelStudent.GradeID);
							if (this.modelGrade != null)
							{
								return string.Concat(new object[]
								{
									"[{\"ID\":\"",
									this.modelStudent.GradeID,
									"\",\"GradeName\":\"",
									this.modelGrade.GradeName,
									"\"}]"
								});
							}
						}
					}
					else
					{
						string text = "SchoolColumnId=" + id;
						DataSet currentTerm = this.bllTerm.GetCurrentTerm(id);
						DataTable dataTable = new DataTable();
						if (currentTerm != null && currentTerm.Tables.Count > 0 && currentTerm.Tables[0].Rows.Count > 0)
						{
							dataTable = this.bllGrade.GetGradeBySchoolYear(id, currentTerm.Tables[0].Rows[0]["SchoolYear"].ToString()).Tables[0];
						}
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow[0],
									"\",\"GradeName\":\"",
									dataRow[2],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00024254 File Offset: 0x00022454
		public string GetClass(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					if (this.adminCommonJC.RoleLevel.Contains(4.ToString()) || this.adminCommonJC.RoleLevel.Contains(3.ToString()) || this.adminCommonJC.RoleLevel.Contains(2.ToString()) || this.adminCommonJC.RoleLevel.Contains(1.ToString()))
					{
						DataTable dataTable = this.bllClass.GetList(0, string.Format("GradeId='{0}'", new Guid(id).ToString()), "OrderId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow[0],
									"\",\"ClassName\":\"",
									dataRow[1],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(6.ToString()))
					{
						AdminCommonJC adminCommonJC = new AdminCommonJC();
						DataSet teachClass = this.bllSubjects.GetTeachClass(adminCommonJC.modelAreaUser.ColumnID, adminCommonJC.UserName, id);
						if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in teachClass.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow[0],
									"\",\"ClassName\":\"",
									dataRow[1],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(8.ToString()))
					{
						string text = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
						text = text.Substring(0, text.Length - 1);
						this.modelStudent = this.bllStudent.GetModelByUserName(text);
						if (this.modelStudent != null)
						{
							this.modelClass = this.bllClass.GetModel(this.modelStudent.ClassID);
							if (this.modelClass != null)
							{
								return string.Concat(new object[]
								{
									"[{\"ID\":\"",
									this.modelStudent.ClassID,
									"\",\"ClassName\":\"",
									this.modelClass.ClassName,
									"\"}]"
								});
							}
						}
					}
					else if (this.adminCommonJC.RoleLevel.Contains(7.ToString()))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value)));
						if (this.modelStudent != null)
						{
							this.modelClass = this.bllClass.GetModel(this.modelStudent.ClassID);
							if (this.modelClass != null)
							{
								return string.Concat(new object[]
								{
									"[{\"ID\":\"",
									this.modelStudent.ClassID,
									"\",\"ClassName\":\"",
									this.modelClass.ClassName,
									"\"}]"
								});
							}
						}
					}
					else
					{
						DataTable dataTable = this.bllClass.GetList(0, string.Format("GradeId='{0}'", new Guid(id).ToString()), "OrderId").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow[0],
									"\",\"ClassName\":\"",
									dataRow[1],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000248EC File Offset: 0x00022AEC
		public string GetTerm(string schoolId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(schoolId))
			{
				DataTable dataTable = this.bllTerm.GetList(0, "SchoolYear='" + this.adminCommonJC.ModelTermInfos(schoolId).SchoolYear + "' and SchoolColumnId=" + schoolId, "EndDate desc").Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							dataRow["ID"],
							"\",\"TermName\":\"",
							dataRow["TermName"],
							"\""
						}));
						stringBuilder.Append("},");
					}
					if (dataTable.Rows.Count > 0)
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00024A84 File Offset: 0x00022C84
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000498 RID: 1176
		private YunEdu.Model.BM_Areas modelBM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000499 RID: 1177
		private YunEdu.BLL.BM_Areas bllBM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400049A RID: 1178
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400049B RID: 1179
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400049C RID: 1180
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400049D RID: 1181
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400049E RID: 1182
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400049F RID: 1183
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040004A0 RID: 1184
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x040004A1 RID: 1185
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x040004A2 RID: 1186
		private AdminCommonJC adminCommonJC = new AdminCommonJC();
	}
}
