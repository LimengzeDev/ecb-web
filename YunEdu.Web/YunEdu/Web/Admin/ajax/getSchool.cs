using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x020000BE RID: 190
	public class getSchool : IHttpHandler
	{
		// Token: 0x0600051B RID: 1307 RVA: 0x00069C74 File Offset: 0x00067E74
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				this.RoleLevel = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (context.Request["type"] == "province")
			{
				context.Response.Write(this.select1());
				return;
			}
			if (context.Request["type"] == "city")
			{
				context.Response.Write(this.select2(context.Request["provinceID"]));
				return;
			}
			if (context.Request["type"] == "district")
			{
				context.Response.Write(this.select3(context.Request["cityID"]));
				return;
			}
			if (context.Request.Form["type"] == "grade")
			{
				context.Response.Write(this.GetGradeBySchoolId(context.Request.Form["schoolId"], context));
				return;
			}
			if (context.Request.Form["type"] == "getGradeByTerm")
			{
				context.Response.Write(this.GetGradeByTermId(context.Request.Form["termId"], context));
				return;
			}
			if (context.Request.Form["type"] == "class")
			{
				context.Response.Write(this.GetClass(context.Request.Form["gradeId"], context));
				return;
			}
			if (context.Request.Form["type"] == "test")
			{
				context.Response.Write(this.GetTests(context.Request.Form["gradeId"], context.Request.Form["classId"], context.Request.Form["termId"]));
				return;
			}
			if (context.Request.Form["type"] == "childSchool")
			{
				context.Response.Write(this.GetChildSchool(context.Request.Form["schoolId"]));
				return;
			}
			if (context.Request.Form["type"] == "term")
			{
				context.Response.Write(this.GetTerm(context.Request.Form["schoolId"]));
				return;
			}
			if (context.Request.Form["type"] == "subject")
			{
				context.Response.Write(this.GetSubject(context.Request.Form["classId"], context));
				return;
			}
			if (context.Request.Form["type"] == "allGrade")
			{
				context.Response.Write(this.GetAllGrade(context.Request.Form["schoolId"]));
				return;
			}
			if (context.Request.Form["type"] == "Depts")
			{
				context.Response.Write(this.GetDepts(context.Request.Form["schoolId"]));
				return;
			}
			if (context.Request.Form["type"] == "getcity" || context.Request.Form["type"] == "getcountry")
			{
				context.Response.Write(this.GetAreaCode(context.Request.Form["type"], context.Request.Form["areaCode"]));
				return;
			}
			if (context.Request.Form["type"] == "getPropertyCode")
			{
				context.Response.Write(this.GetPropertyCode(context.Request.Form["gradeId"]));
				return;
			}
			if (context.Request.Form["type"] == "jcconfig")
			{
				context.Response.Write(this.GetJC_Config(context.Request.Form["hid"]));
				return;
			}
			if (context.Request.Form["type"] == "GetDept")
			{
				this.GetDeptWithDepth(context);
				return;
			}
			if (context.Request.Form["type"] == "IsGradePropertyCode")
			{
				context.Response.Write(this.IsGradePropertyCode(context.Request.Form["gradeId"]));
				return;
			}
			if (context.Request.Form["type"] == "GetClassPropertyCode")
			{
				context.Response.Write(this.GetClassPropertyCode(context.Request.Form["classId"]));
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0006A208 File Offset: 0x00068408
		public string select1()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=0 and IsDelete=0", "ColumnOrder asc", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new object[]
				{
					"\"ProvinceID\":\"",
					dataRow[0],
					"\",\"ProvinceName\":\"",
					dataRow[1],
					"\""
				}));
				stringBuilder.Append("},");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0006A310 File Offset: 0x00068510
		public string select2(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return "[]";
			}
			if (!id.Equals("0"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0", "ColumnOrder asc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"CityID\":\"",
						dataRow[0],
						"\",\"CityName\":\"",
						dataRow[1],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
			return "[]";
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0006A448 File Offset: 0x00068648
		public string select3(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return "[]";
			}
			if (!id.Equals("0"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				foreach (object obj in GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0 and IsSub=0 ", "customOrderId asc,ColumnOrder asc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"DistrictID\":\"",
						dataRow[0],
						"\",\"DistrictName\":\"",
						dataRow[1],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
			return "[]";
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0006A580 File Offset: 0x00068780
		public string GetTerm(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_TermInfos jc_TermInfos = new YunEdu.BLL.JC_TermInfos();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = jc_TermInfos.GetList(0, "SchoolColumnId=" + id, "EndDate desc").Tables[0];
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
							"\",\"TermName\":\"[",
							dataRow["SchoolYear"],
							"]",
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

		// Token: 0x06000520 RID: 1312 RVA: 0x0006A6EC File Offset: 0x000688EC
		public string GetGradeBySchoolId(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					if (this.RoleLevel.Contains(4.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(1.ToString()))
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
					else if (this.RoleLevel.Contains(6.ToString()))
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
					else if (this.RoleLevel.Contains(8.ToString()))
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
					else if (this.RoleLevel.Contains(7.ToString()))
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

		// Token: 0x06000521 RID: 1313 RVA: 0x0006AD6C File Offset: 0x00068F6C
		public string GetGradeByTermId(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					YunEdu.Model.JC_TermInfos model = this.bllTerm.GetModel(new Guid(id));
					if (this.RoleLevel.Contains(4.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(1.ToString()))
					{
						DataTable dataTable = this.bllGrade.GetList(0, string.Concat(new object[]
						{
							"SchoolColumnId=",
							model.SchoolColumnId,
							"and SchoolYear='",
							model.SchoolYear,
							"'"
						}), "OrderId").Tables[0];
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
					else if (this.RoleLevel.Contains(6.ToString()))
					{
						DataSet model2 = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join JC_GradeInfos b on a.GradeID=b.ID and a.TeacherNo='{0}'", DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value)), "distinct b.ID,b.GradeName", "a.TermID='" + id + "'", null);
						if (model2 != null && model2.Tables.Count > 0 && model2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in model2.Tables[0].Rows)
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
					else if (this.RoleLevel.Contains(8.ToString()))
					{
						string text = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
						text = text.Substring(0, text.Length - 1);
						this.modelStudent = this.bllStudent.GetModelByUserName(text);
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
					else if (this.RoleLevel.Contains(7.ToString()))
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
						DataTable dataTable2 = this.bllGrade.GetList(0, string.Concat(new object[]
						{
							"SchoolColumnId=",
							model.SchoolColumnId,
							"and SchoolYear='",
							model.SchoolYear,
							"'"
						}), "OrderId").Tables[0];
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

		// Token: 0x06000522 RID: 1314 RVA: 0x0006B3AC File Offset: 0x000695AC
		private string GetAllGrade(string schoolId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!schoolId.Equals("0") && !string.IsNullOrEmpty(schoolId))
			{
				DataTable dataTable = GetRecordByPageOrder.GetModel("JC_GradeInfos a left join Site_Dictionary b on b.DictTypeId=40 and a.GradeCode=b.DictValue", "b.DictValue,b.DictText,a.OrderId", "SchoolColumnID=" + schoolId, null).Tables[0];
				DataView defaultView = dataTable.DefaultView;
				defaultView.Sort = "OrderId";
				dataTable = defaultView.ToTable();
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"GradeCode\":\"",
							dataRow["DictValue"],
							"\",\"GradeName\":\"",
							dataRow["DictText"],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0006B50C File Offset: 0x0006970C
		private string GetClass(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					if (this.RoleLevel.Contains(4.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(1.ToString()))
					{
						DataTable dataTable = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", new Guid(id).ToString()), "OrderId").Tables[0];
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
					else if (this.RoleLevel.Contains(6.ToString()))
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
					else if (this.RoleLevel.Contains(8.ToString()))
					{
						string text = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
						text = text.Substring(0, text.Length - 1);
						this.modelStudent = this.bllStudent.GetModelByUserName(text);
						if (this.modelStudent != null)
						{
							this.modelClass = jc_ClassInfos.GetModel(this.modelStudent.ClassID);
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
					else if (this.RoleLevel.Contains(7.ToString()))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value)));
						if (this.modelStudent != null)
						{
							this.modelClass = jc_ClassInfos.GetModel(this.modelStudent.ClassID);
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
						DataTable dataTable2 = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", new Guid(id).ToString()), "OrderId").Tables[0];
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

		// Token: 0x06000524 RID: 1316 RVA: 0x0006BAC0 File Offset: 0x00069CC0
		private string GetTests(string gradeid, string classid, string termid)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_Tests jc_Tests = new YunEdu.BLL.JC_Tests();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(gradeid))
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(classid))
				{
					text = " and CLASSID='" + classid + "'";
				}
				if (!string.IsNullOrEmpty(termid))
				{
					text = text + " and TermId='" + termid + "'";
				}
				else
				{
					text += " and TermId=(select id from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=JC_Tests.SchoolColumnId)";
				}
				DataTable dataTable = jc_Tests.GetDistinctTestInfos(string.Format("GradeID='{0}'" + text, gradeid)).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"ID\":\"",
						dataRow["ID"],
						"\",\"TestName\":\"",
						dataRow["TestName"],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0006BC34 File Offset: 0x00069E34
		private string GetDepts(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id) && !id.Equals("0"))
			{
				DataTable dataTable = jc_Department.GetList(0, "ColumnId=" + id, "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							dataRow["ID"],
							"\",\"DeptName\":\"",
							dataRow["DeptName"],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0006BD80 File Offset: 0x00069F80
		private void GetDeptWithDepth(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			string text = context.Request.Form["columnId"];
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(text) && !text.Equals("0"))
			{
				DataTable dataTable = jc_Department.GetList(0, "ColumnId=" + text, "OrderId").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						for (int i = 1; i < int.Parse(dataRow["DeptDepth"].ToString()); i++)
						{
							dataRow["DeptName"] = "---" + dataRow["DeptName"].ToString();
						}
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							dataRow2["ID"],
							"\",\"DeptName\":\"",
							dataRow2["DeptName"],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0006BF84 File Offset: 0x0006A184
		public string GetChildSchool(string id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id) && !id.Equals("0"))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("BM_Areas", 0, "columnId,AreaName", "parentId=" + id + " and IsDelete=0", "ColumnOrder asc", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
					YunEdu.BLL.BM_Areas bm_Areas2 = new YunEdu.BLL.BM_Areas();
					bm_Areas = bm_Areas2.GetModel(int.Parse(id));
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"SchoolId\":\"",
						bm_Areas.ColumnID,
						"\",\"SchoolName\":\"",
						bm_Areas.AreaName,
						"\""
					}));
					stringBuilder.Append("},");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"SchoolId\":\"",
							dataRow[0],
							"\",\"SchoolName\":\"",
							dataRow[1],
							"\""
						}));
						stringBuilder.Append("},");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0006C14C File Offset: 0x0006A34C
		private string GetAreaCode(string type, string id)
		{
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			string text = "DictTypeId=50 and ";
			if (type == "getcity")
			{
				text += "LEN(DictValue)=4 ";
			}
			else if (type == "getcountry")
			{
				text += "LEN(DictValue)=6 ";
			}
			text = text + "and DictValue like '" + id + "%'";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = site_Dictionary.GetList(text).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append("{");
					stringBuilder.Append(string.Concat(new object[]
					{
						"\"DictValue\":\"",
						dataRow[3],
						"\",\"DictText\":\"",
						dataRow[2],
						"\""
					}));
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0006C2AC File Offset: 0x0006A4AC
		private string GetSubject(string id, HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			new YunEdu.BLL.JC_ClassInfos();
			if (context.Request.Cookies["UserId"] != null)
			{
				stringBuilder.Append("[");
				if (!string.IsNullOrEmpty(id))
				{
					if (this.RoleLevel.Contains(4.ToString()) || this.RoleLevel.Contains(3.ToString()) || this.RoleLevel.Contains(2.ToString()) || this.RoleLevel.Contains(1.ToString()))
					{
						DataTable dataTable = new YunEdu.BLL.JC_GradeSubjectConfig().GetSubjectByClassID(id, "DictText,DictValue", false).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"SubjectCode\":\"",
									dataRow["DictValue"],
									"\",\"SubjectName\":\"",
									dataRow["DictText"],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.RoleLevel.Contains(6.ToString()))
					{
						DataSet model = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue and a.TeacherNo='{0}' and a.ClassID='{1}'", DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value), id), "a.SubjectCode,b.DictText", "", null);
						if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in model.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"SubjectCode\":\"",
									dataRow2["SubjectCode"],
									"\",\"SubjectName\":\"",
									dataRow2["DictText"],
									"\""
								}));
								stringBuilder.Append("},");
							}
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
					}
					else if (this.RoleLevel.Contains(8.ToString()))
					{
						string text = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
						text = text.Substring(0, text.Length - 1);
						this.modelStudent = this.bllStudent.GetModelByUserName(text);
						if (this.modelStudent != null)
						{
							DataSet model = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue and a.ClassID='{0}'", this.modelStudent.ClassID), "a.SubjectCode,b.DictText", "", null);
							if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
							{
								foreach (object obj3 in model.Tables[0].Rows)
								{
									DataRow dataRow3 = (DataRow)obj3;
									stringBuilder.Append("{");
									stringBuilder.Append(string.Concat(new object[]
									{
										"\"SubjectCode\":\"",
										dataRow3["SubjectCode"],
										"\",\"SubjectName\":\"",
										dataRow3["DictText"],
										"\""
									}));
									stringBuilder.Append("},");
								}
								stringBuilder.Remove(stringBuilder.Length - 1, 1);
							}
						}
					}
					else if (this.RoleLevel.Contains(7.ToString()))
					{
						this.modelStudent = this.bllStudent.GetModel(new Guid(DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value)));
						if (this.modelStudent != null)
						{
							DataSet model = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue and a.ClassID='{0}'", this.modelStudent.ClassID), "a.SubjectCode,b.DictText", "", null);
							if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
							{
								foreach (object obj4 in model.Tables[0].Rows)
								{
									DataRow dataRow4 = (DataRow)obj4;
									stringBuilder.Append("{");
									stringBuilder.Append(string.Concat(new object[]
									{
										"\"SubjectCode\":\"",
										dataRow4["SubjectCode"],
										"\",\"SubjectName\":\"",
										dataRow4["DictText"],
										"\""
									}));
									stringBuilder.Append("},");
								}
								stringBuilder.Remove(stringBuilder.Length - 1, 1);
							}
						}
					}
					else
					{
						DataTable dataTable2 = GetRecordByPageOrder.GetModel(string.Format("JC_Subjects a join Site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue and a.ClassID='{0}'", id), "a.SubjectCode,b.DictText", "", null).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							foreach (object obj5 in dataTable2.Rows)
							{
								DataRow dataRow5 = (DataRow)obj5;
								stringBuilder.Append("{");
								stringBuilder.Append(string.Concat(new object[]
								{
									"\"SubjectCode\":\"",
									dataRow5["SubjectCode"],
									"\",\"SubjectName\":\"",
									dataRow5["DictText"],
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

		// Token: 0x0600052A RID: 1322 RVA: 0x0006C9DC File Offset: 0x0006ABDC
		private string GetPropertyCode(string id)
		{
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
			stringBuilder.Append("[");
			if (!string.IsNullOrEmpty(id))
			{
				DataTable dataTable = site_Dictionary.GetList("DictTypeId=48 and DictValue in (select  distinct ClassPropertyCode from dbo.JC_ClassInfos where GradeId='" + id + "')").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["DictValue"].ToString() == "3")
					{
						flag = false;
						stringBuilder.Append("{");
						stringBuilder.Append("\"ID\":\"3\",\"PropertyCode\":\"全年级\"");
						stringBuilder.Append("},");
					}
					else
					{
						stringBuilder.Append("{");
						stringBuilder.Append(string.Concat(new object[]
						{
							"\"ID\":\"",
							dataRow["DictValue"],
							"\",\"PropertyCode\":\"",
							dataRow["DictText"],
							"\""
						}));
						stringBuilder.Append("},");
					}
				}
				if (flag)
				{
					stringBuilder.Append("{");
					stringBuilder.Append("\"ID\":\"3\",\"PropertyCode\":\"全年级\"");
					stringBuilder.Append("},");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0006CB7C File Offset: 0x0006AD7C
		private string GetJC_Config(string areaId)
		{
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			DataSet list = jc_Config.GetList("AreaId=" + areaId);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("{");
				stringBuilder.Append(string.Concat(new string[]
				{
					"\"ID\":\"",
					dataRow["ID"].ToString(),
					"\",\"Name\":\"",
					dataRow["SystemName"].ToString(),
					"\""
				}));
				stringBuilder.Append("},");
			}
			if (list.Tables[0].Rows.Count > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0006CCBC File Offset: 0x0006AEBC
		private string IsGradePropertyCode(string gradeId)
		{
			YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(new Guid(gradeId));
			string result;
			if (model != null && (model.GradeCode == "32" || model.GradeCode == "33"))
			{
				if (this.bllClass.GetRecordCount("GradeId='" + gradeId + "'AND ClassPropertyCode='2'") > 0)
				{
					result = "2";
				}
				else if (this.bllClass.GetRecordCount("GradeId='" + gradeId + "'AND ClassPropertyCode='1'") > 0)
				{
					result = "1";
				}
				else
				{
					result = "3";
				}
			}
			else
			{
				result = "3";
			}
			return result;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0006CD64 File Offset: 0x0006AF64
		private string GetClassPropertyCode(string classId)
		{
			string result = "";
			YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(new Guid(classId));
			if (model != null)
			{
				result = model.ClassPropertyCode;
			}
			return result;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0006CD94 File Offset: 0x0006AF94
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A7A RID: 2682
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000A7B RID: 2683
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000A7C RID: 2684
		private YunEdu.BLL.JC_Subjects bllSubjects = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000A7D RID: 2685
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000A7E RID: 2686
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000A7F RID: 2687
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000A80 RID: 2688
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000A81 RID: 2689
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000A82 RID: 2690
		private string[] RoleLevel;
	}
}
