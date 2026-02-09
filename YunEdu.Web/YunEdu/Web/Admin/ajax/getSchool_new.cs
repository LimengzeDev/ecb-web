using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x02000033 RID: 51
	public class getSchool_new : IHttpHandler
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00010788 File Offset: 0x0000E988
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			string key;
			switch (key = context.Request["type"])
			{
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
				context.Response.Write(this.GetTerm(context.Request["schoolId"]));
				return;
			case "Grade":
				context.Response.Write(this.GetGradeBySchoolId(context.Request["schoolId"], context));
				return;
			case "Class":
				context.Response.Write(this.GetClass(context.Request["gradeId"], context));
				return;
			case "Timetable":
				context.Response.Write(this.GetTimeTable(context.Request["classId"]));
				break;

				return;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00010960 File Offset: 0x0000EB60
		public string GetTimeTable(string _classId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(_classId))
			{
				this.modelClass = this.bllClass.GetModel(new Guid(_classId));
				if (this.modelClass != null)
				{
					YunEdu.Model.JC_TermInfos jc_TermInfos = this.adminCommonJC.ModelTermInfos(this.modelClass.SchoolId);
					if (jc_TermInfos != null)
					{
						DataTable timetable = new YunEdu.BLL.JC_Timetable().GetTimetable(this.modelClass.ID, jc_TermInfos.ID);
						if (timetable.Rows.Count > 0)
						{
							stringBuilder.Append("[");
							for (int i = 1; i <= 7; i++)
							{
								DataRow[] array = timetable.Select("Weekday=" + i);
								if (array.Length > 0)
								{
									StringBuilder stringBuilder2 = new StringBuilder();
									stringBuilder.Append("{\"WeekDay\":\"" + i + "\",");
									stringBuilder.Append("\"Class\":[{");
									foreach (DataRow dataRow in array)
									{
										stringBuilder2.Append(string.Concat(new object[]
										{
											"\"Class",
											dataRow["Class"],
											"\":\"",
											dataRow["SubjectName"],
											"\","
										}));
									}
									stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
									stringBuilder.Append(stringBuilder2.ToString() + "}]},");
								}
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
							stringBuilder.Append("]");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00010B18 File Offset: 0x0000ED18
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

		// Token: 0x0600011B RID: 283 RVA: 0x00010CEC File Offset: 0x0000EEEC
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
								DataRow dataRow2 = (DataRow)obj2;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow2["ID"],
									"\",\"GradeName\":\"",
									dataRow2["GradeName"],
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
						"SchoolColumnId=" + id;
						DataSet currentTerm2 = this.bllTerm.GetCurrentTerm(id);
						DataTable dataTable2 = new DataTable();
						if (currentTerm2 != null && currentTerm2.Tables.Count > 0 && currentTerm2.Tables[0].Rows.Count > 0)
						{
							dataTable2 = this.bllGrade.GetGradeBySchoolYear(id, currentTerm2.Tables[0].Rows[0]["SchoolYear"].ToString()).Tables[0];
						}
						if (dataTable2.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable2.Rows)
							{
								DataRow dataRow3 = (DataRow)obj3;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow3[0],
									"\",\"GradeName\":\"",
									dataRow3[2],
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

		// Token: 0x0600011C RID: 284 RVA: 0x00011390 File Offset: 0x0000F590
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
								DataRow dataRow2 = (DataRow)obj2;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow2[0],
									"\",\"ClassName\":\"",
									dataRow2[1],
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
						DataTable dataTable2 = this.bllClass.GetList(0, string.Format("GradeId='{0}'", new Guid(id).ToString()), "OrderId").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							foreach (object obj3 in dataTable2.Rows)
							{
								DataRow dataRow3 = (DataRow)obj3;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"ID\":\"",
									dataRow3[0],
									"\",\"ClassName\":\"",
									dataRow3[1],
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

		// Token: 0x0600011D RID: 285 RVA: 0x00011970 File Offset: 0x0000FB70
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00011AD0 File Offset: 0x0000FCD0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000274 RID: 628
		private YunEdu.Model.BM_Areas modelBM_Areas = new YunEdu.Model.BM_Areas();

		// Token: 0x04000275 RID: 629
		private YunEdu.BLL.BM_Areas bllBM_Areas = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000276 RID: 630
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000277 RID: 631
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000278 RID: 632
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000279 RID: 633
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400027A RID: 634
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400027B RID: 635
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400027C RID: 636
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x0400027D RID: 637
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400027E RID: 638
		private AdminCommonJC adminCommonJC = new AdminCommonJC();
	}
}
