using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200000B RID: 11
	public class contact : IHttpHandler
	{
		// Token: 0x0600008E RID: 142 RVA: 0x0000E6B8 File Offset: 0x0000C8B8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GetContact":
					this.GetContact(context);
					break;
				case "Getparents":
					this.Getparents(context);
					break;
				case "GetChildTeacher":
					this.GetChildTeacher(context);
					break;
				case "GetTeacherDetail":
					this.GetTeacherDetail(context);
					break;
				case "GetGrade":
					this.GetGrade(context);
					break;
				case "Getclassparents":
					this.Getclassparents(context);
					break;
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000E7C0 File Offset: 0x0000C9C0
		private void Getclassparents(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["ClassName"];
			string keyword = context.Request.QueryString["keyword"];
			string text3 = context.Request.QueryString["UserName"];
			DataSet dataSet = new DataSet();
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				List<contact.CollapseEntity> list = new List<contact.CollapseEntity>();
				contact.CollapseEntity collapseEntity = new contact.CollapseEntity
				{
					id = text,
					name = text2,
					parentId = "0"
				};
				DataSet listByClassId = new ECB.API.BLL.JC_StudentInfos().GetListByClassId(new Guid(collapseEntity.id), keyword);
				if (listByClassId != null && listByClassId.Tables.Count > 0 && listByClassId.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in listByClassId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						contact.CollapseEntity collapseEntity2 = new contact.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["StudentName"].ToString(),
							no = dataRow["StudentName"].ToString(),
							userphoto = dataRow["Photo"].ToString(),
							parentId = collapseEntity.id
						};
						collapseEntity.childs.Add(collapseEntity2);
						DataSet listByStudentId = this.bll_family.GetListByStudentId(new Guid(collapseEntity2.id));
						if (listByStudentId != null && listByStudentId.Tables.Count > 0 && listByStudentId.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listByStudentId.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								contact.CollapseEntity item = new contact.CollapseEntity
								{
									id = dataRow2["ID"].ToString(),
									name = dataRow2["DictText"].ToString(),
									telephone = dataRow2["TelPhone"].ToString(),
									parentId = collapseEntity2.id
								};
								collapseEntity2.childs.Add(item);
							}
						}
					}
				}
				list.Add(collapseEntity);
				actionResult.code = true;
				actionResult.data = list;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未选择班级";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000EB94 File Offset: 0x0000CD94
		private void GetTeacherDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["UserId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.UserInfos modelByUserId = new ECB.API.BLL.UserInfos().GetModelByUserId(new Guid(text));
				if (modelByUserId != null)
				{
					actionResult.code = true;
					actionResult.data = modelByUserId;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000EC64 File Offset: 0x0000CE64
		private void GetChildTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string userName = context.Request.QueryString["UserName"];
			DataSet dataSet = new DataSet();
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				dataSet = this.bll_family.GetClassList(curTerm.ID, userName);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					List<contact.CollapseEntity> list = new List<contact.CollapseEntity>();
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						contact.CollapseEntity collapseEntity = new contact.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["StudentName"].ToString() + "的老师",
							parentId = dataRow["GradeID"].ToString()
						};
						DataSet subjects = new ECB.API.BLL.JC_Subjects().GetSubjects(num, new Guid(collapseEntity.parentId), new Guid(collapseEntity.id));
						if (subjects != null && subjects.Tables.Count > 0 && subjects.Tables[0].Rows.Count > 0)
						{
							DataTable dataTable = new ECB.API.BLL.JC_ClassInfos().GetHeadtecher(new Guid(collapseEntity.id)).Tables[0];
							if (dataTable != null && dataTable.Rows.Count > 0)
							{
								contact.CollapseEntity item = new contact.CollapseEntity
								{
									id = dataTable.Rows[0]["UserId"].ToString(),
									name = dataTable.Rows[0]["CName"].ToString(),
									UserTypeName = "班主任",
									telephone = ((dataTable.Rows[0]["MobilePhone"].ToString() != "") ? DESEncrypt.Decrypt(dataTable.Rows[0]["MobilePhone"].ToString()) : ""),
									userphoto = dataTable.Rows[0]["Photo"].ToString(),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(item);
							}
							foreach (object obj2 in subjects.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								contact.CollapseEntity item2 = new contact.CollapseEntity
								{
									id = dataRow2["UserId"].ToString(),
									name = dataRow2["TName"].ToString(),
									UserTypeName = dataRow2["SubjectName"].ToString() + "老师",
									telephone = ((dataRow2["MobilePhone"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString()) : ""),
									userphoto = dataRow2["Photo"].ToString(),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(item2);
							}
						}
						list.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.data = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到部门信息";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000F178 File Offset: 0x0000D378
		private void GetGrade(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["keyword"];
			string text3 = context.Request.QueryString["RoleLevel"];
			string teacherNo = context.Request.QueryString["UserName"];
			DataTable dataTable = new DataTable();
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (text3.Contains(4.ToString()))
				{
					dataTable = new ECB.API.BLL.JC_GradeInfos().GetGradeBySchoolId(num.ToString()).Tables[0];
				}
				else if (text3.Contains(6.ToString()))
				{
					dataTable = new ECB.API.BLL.JC_Subjects().GetTeachGrade(num, teacherNo).Tables[0];
				}
				List<contact.CollapseEntity> list = new List<contact.CollapseEntity>();
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataSet dataSet = new DataSet();
						if (text3.Contains(4.ToString()))
						{
							dataSet = new ECB.API.BLL.JC_ClassInfos().GetList(0, "GradeId='" + dataRow["ID"].ToString() + "'", "OrderId,ClassName");
						}
						else if (text3.Contains(6.ToString()))
						{
							dataSet = new ECB.API.BLL.JC_Subjects().GetTeachClass(num, teacherNo, dataRow["ID"].ToString());
						}
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							contact.CollapseEntity collapseEntity = new contact.CollapseEntity
							{
								id = dataRow["ID"].ToString(),
								name = dataRow["GradeName"].ToString(),
								parentId = text.ToString()
							};
							if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
							{
								foreach (object obj2 in dataSet.Tables[0].Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									contact.CollapseEntity item = new contact.CollapseEntity
									{
										id = dataRow2["ID"].ToString(),
										name = dataRow2["ClassName"].ToString(),
										parentId = collapseEntity.id
									};
									collapseEntity.childs.Add(item);
								}
							}
							list.Add(collapseEntity);
						}
					}
				}
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000F5C0 File Offset: 0x0000D7C0
		private void Getparents(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string keyword = context.Request.QueryString["keyword"];
			string text2 = context.Request.QueryString["RoleLevel"];
			string text3 = context.Request.QueryString["UserName"];
			DataTable dataTable = new DataTable();
			DataSet dataSet = new DataSet();
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (text2.Contains(4.ToString()))
				{
					dataSet = new ECB.API.BLL.JC_ClassInfos().GetClassBySchoolId(num.ToString());
				}
				else if (text2.Contains(6.ToString()))
				{
					dataSet = new ECB.API.BLL.JC_Subjects().GetTeachClass(num, text3, "");
				}
				else if (text2.Contains(8.ToString()))
				{
					dataSet = this.bll_family.GetClassList(curTerm.ID, text3);
				}
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					List<contact.CollapseEntity> list = new List<contact.CollapseEntity>();
					foreach (object obj in dataSet.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						contact.CollapseEntity collapseEntity = new contact.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["ClassName"].ToString(),
							parentId = text.ToString()
						};
						DataSet listByClassId = new ECB.API.BLL.JC_StudentInfos().GetListByClassId(new Guid(collapseEntity.id), keyword);
						if (listByClassId != null && listByClassId.Tables.Count > 0 && listByClassId.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listByClassId.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								contact.CollapseEntity collapseEntity2 = new contact.CollapseEntity
								{
									id = dataRow2["ID"].ToString(),
									name = dataRow2["StudentName"].ToString(),
									no = dataRow2["StudentName"].ToString(),
									userphoto = dataRow2["Photo"].ToString(),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(collapseEntity2);
								DataSet listByStudentId = this.bll_family.GetListByStudentId(new Guid(collapseEntity2.id));
								if (listByStudentId != null && listByStudentId.Tables.Count > 0 && listByStudentId.Tables[0].Rows.Count > 0)
								{
									foreach (object obj3 in listByStudentId.Tables[0].Rows)
									{
										DataRow dataRow3 = (DataRow)obj3;
										contact.CollapseEntity item = new contact.CollapseEntity
										{
											id = dataRow3["ID"].ToString(),
											name = dataRow3["DictText"].ToString(),
											telephone = dataRow3["TelPhone"].ToString(),
											parentId = collapseEntity2.id
										};
										collapseEntity2.childs.Add(item);
									}
								}
							}
						}
						list.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.data = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到部门信息";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000FB1C File Offset: 0x0000DD1C
		private void GetContact(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string keyword = context.Request.QueryString["keyword"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataSet list = this.bll_Department.GetList(0, "ColumnId=" + num + " and ParentId=0", "DeptDepth");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<contact.CollapseEntity> list2 = new List<contact.CollapseEntity>();
					contact.CollapseEntity collapseEntity;
					DataSet contactList;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						collapseEntity = new contact.CollapseEntity
						{
							id = dataRow["DeptPath"].ToString(),
							name = dataRow["DeptName"].ToString(),
							parentId = "0"
						};
						contactList = this.bll_TeacherDept.GetContactList(num.ToString(), keyword, "='" + collapseEntity.id + "'");
						if (contactList != null && contactList.Tables.Count > 0 && contactList.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in contactList.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								contact.CollapseEntity item = new contact.CollapseEntity
								{
									id = dataRow2["UserID"].ToString(),
									name = dataRow2["TName"].ToString(),
									no = dataRow2["UserNo"].ToString(),
									birthday = dataRow2["Birthday"].ToString(),
									userphoto = dataRow2["Photo"].ToString(),
									idcard = ((dataRow2["IdCard"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["IdCard"].ToString()) : ""),
									telephone = ((dataRow2["MobilePhone"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString()) : ""),
									email = ((dataRow2["Email"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["Email"].ToString()) : ""),
									UserQQ = dataRow2["UserQQ"].ToString(),
									UserTypeName = ((dataRow2["UserTypeName"].ToString() == "普通教师") ? "" : ((dataRow2["UserTypeName"].ToString() == "无") ? "" : ((dataRow2["UserTypeName"].ToString() == "其他") ? "" : dataRow2["UserTypeName"].ToString()))),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(item);
							}
						}
						list2.Add(collapseEntity);
					}
					collapseEntity = new contact.CollapseEntity
					{
						id = "0",
						name = "其他",
						parentId = "0"
					};
					contactList = this.bll_TeacherDept.GetContactList(num.ToString(), keyword, " is null");
					if (contactList != null && contactList.Tables.Count > 0 && contactList.Tables[0].Rows.Count > 0)
					{
						foreach (object obj3 in contactList.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							contact.CollapseEntity item = new contact.CollapseEntity
							{
								id = dataRow2["UserID"].ToString(),
								name = dataRow2["TName"].ToString(),
								no = dataRow2["UserNo"].ToString(),
								birthday = dataRow2["Birthday"].ToString(),
								userphoto = dataRow2["Photo"].ToString(),
								idcard = ((dataRow2["IdCard"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["IdCard"].ToString()) : ""),
								telephone = ((dataRow2["MobilePhone"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["MobilePhone"].ToString()) : ""),
								email = ((dataRow2["Email"].ToString() != "") ? DESEncrypt.Decrypt(dataRow2["Email"].ToString()) : ""),
								UserQQ = dataRow2["UserQQ"].ToString(),
								UserTypeName = ((dataRow2["UserTypeName"].ToString() == "普通教师") ? "" : ((dataRow2["UserTypeName"].ToString() == "无") ? "" : ((dataRow2["UserTypeName"].ToString() == "其他") ? "" : dataRow2["UserTypeName"].ToString()))),
								parentId = "0"
							};
							collapseEntity.childs.Add(item);
						}
					}
					list2.Add(collapseEntity);
					actionResult.code = true;
					actionResult.data = list2;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到部门信息";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0001032C File Offset: 0x0000E52C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000033 RID: 51
		private ECB.API.BLL.JC_Department bll_Department = new ECB.API.BLL.JC_Department();

		// Token: 0x04000034 RID: 52
		private ECB.API.BLL.JC_TeacherDept bll_TeacherDept = new ECB.API.BLL.JC_TeacherDept();

		// Token: 0x04000035 RID: 53
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000036 RID: 54
		private ECB.API.BLL.JC_FamilyInfos bll_family = new ECB.API.BLL.JC_FamilyInfos();

		// Token: 0x0200000C RID: 12
		private class CollapseEntity
		{
			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000097 RID: 151 RVA: 0x00010374 File Offset: 0x0000E574
			// (set) Token: 0x06000098 RID: 152 RVA: 0x0001038B File Offset: 0x0000E58B
			public string name { get; set; }

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000099 RID: 153 RVA: 0x00010394 File Offset: 0x0000E594
			// (set) Token: 0x0600009A RID: 154 RVA: 0x000103AB File Offset: 0x0000E5AB
			public string id { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600009B RID: 155 RVA: 0x000103B4 File Offset: 0x0000E5B4
			// (set) Token: 0x0600009C RID: 156 RVA: 0x000103CB File Offset: 0x0000E5CB
			public string no { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600009D RID: 157 RVA: 0x000103D4 File Offset: 0x0000E5D4
			// (set) Token: 0x0600009E RID: 158 RVA: 0x000103EB File Offset: 0x0000E5EB
			public string birthday { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x0600009F RID: 159 RVA: 0x000103F4 File Offset: 0x0000E5F4
			// (set) Token: 0x060000A0 RID: 160 RVA: 0x0001040B File Offset: 0x0000E60B
			public string userphoto { get; set; }

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060000A1 RID: 161 RVA: 0x00010414 File Offset: 0x0000E614
			// (set) Token: 0x060000A2 RID: 162 RVA: 0x0001042B File Offset: 0x0000E62B
			public string idcard { get; set; }

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x060000A3 RID: 163 RVA: 0x00010434 File Offset: 0x0000E634
			// (set) Token: 0x060000A4 RID: 164 RVA: 0x0001044B File Offset: 0x0000E64B
			public string telephone { get; set; }

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x060000A5 RID: 165 RVA: 0x00010454 File Offset: 0x0000E654
			// (set) Token: 0x060000A6 RID: 166 RVA: 0x0001046B File Offset: 0x0000E66B
			public string email { get; set; }

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x060000A7 RID: 167 RVA: 0x00010474 File Offset: 0x0000E674
			// (set) Token: 0x060000A8 RID: 168 RVA: 0x0001048B File Offset: 0x0000E68B
			public string UserQQ { get; set; }

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x060000A9 RID: 169 RVA: 0x00010494 File Offset: 0x0000E694
			// (set) Token: 0x060000AA RID: 170 RVA: 0x000104AB File Offset: 0x0000E6AB
			public string UserTypeName { get; set; }

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x060000AB RID: 171 RVA: 0x000104B4 File Offset: 0x0000E6B4
			// (set) Token: 0x060000AC RID: 172 RVA: 0x000104CB File Offset: 0x0000E6CB
			public string parentId { get; set; }

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x060000AD RID: 173 RVA: 0x000104D4 File Offset: 0x0000E6D4
			// (set) Token: 0x060000AE RID: 174 RVA: 0x000104EB File Offset: 0x0000E6EB
			public string path { get; set; }

			// Token: 0x04000037 RID: 55
			public List<contact.CollapseEntity> childs = new List<contact.CollapseEntity>();
		}
	}
}
