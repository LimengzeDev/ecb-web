using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000011 RID: 17
	public class ecb_classcadre : IHttpHandler
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00013154 File Offset: 0x00011354
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "InitClassCadre":
					this.InitClassCadre(context);
					break;
				case "AssignClassCadre":
					this.AssignClassCadre(context);
					break;
				case "AddClassPosition":
					this.AddClassPosition(context);
					break;
				case "DelClassCadre":
					this.DelClassCadre(context);
					break;
				case "GetClassStudentList":
					this.GetClassStudentList(context);
					break;
				case "ClassInfo":
					this.ClassInfo(context);
					break;
				case "IsHeadTeacher":
					this.IsHeadTeacher(context);
					break;
				}
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00013278 File Offset: 0x00011478
		private void InitClassCadre(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["UserId"];
			string text2 = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_ClassCadre.ExistsCadreNameList(text2).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					ECB.API.Model.ecb_ClassCadre ecb_ClassCadre = new ECB.API.Model.ecb_ClassCadre();
					ecb_ClassCadre.Remark = "";
					ecb_ClassCadre.CreateDate = DateTime.Now;
					ecb_ClassCadre.CreateUserId = new Guid(text);
					ecb_ClassCadre.ColumnId = int.Parse(s);
					ecb_ClassCadre.ColumnPath = columnPath;
					ecb_ClassCadre.ClassId = new Guid(text2);
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						ecb_ClassCadre.CadreName = dataTable.Rows[i]["DictText"].ToString();
						ecb_ClassCadre.OrderId = (int)dataTable.Rows[i]["DictTextOrder"];
						this.bll_ClassCadre.Add(ecb_ClassCadre);
					}
				}
				DataTable data = this.bll_ClassCadre.GetClassCadreList(text2).Tables[0];
				actionResult.code = true;
				actionResult.data = data;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "获取教师id有误！";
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

		// Token: 0x060000D7 RID: 215 RVA: 0x0001347C File Offset: 0x0001167C
		private void AssignClassCadre(HttpContext context)
		{
			string arg = "1";
			string arg2 = "添加成功";
			string arg3 = "1";
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["UserId"];
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["StudentId"];
			string g2 = context.Request.QueryString["CadreId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			string a = context.Request.QueryString["Status"];
			string g3 = context.Request.QueryString["ConfigId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.ecb_ClasscadreConfig ecb_ClasscadreConfig = new ECB.API.Model.ecb_ClasscadreConfig();
				ecb_ClasscadreConfig.cadreId = new Guid(g2);
				ecb_ClasscadreConfig.ClassId = new Guid(text);
				ecb_ClasscadreConfig.CreateDate = DateTime.Now;
				ecb_ClasscadreConfig.CreateUserId = new Guid(g);
				ecb_ClasscadreConfig.ColumnId = int.Parse(s);
				ecb_ClasscadreConfig.ColumnPath = columnPath;
				if (a == "0")
				{
					if (text2.Contains(","))
					{
						string[] array = text2.Split(new char[]
						{
							','
						});
						for (int i = 0; i < array.Length; i++)
						{
							ecb_ClasscadreConfig.StudentId = new Guid(array[i]);
							this.bll_ClasscadreConfig.Add(ecb_ClasscadreConfig);
						}
					}
					else
					{
						ecb_ClasscadreConfig.StudentId = new Guid(text2);
						this.bll_ClasscadreConfig.Add(ecb_ClasscadreConfig);
					}
				}
				else
				{
					ECB.API.Model.ecb_ClasscadreConfig model = this.bll_ClasscadreConfig.GetModel(new Guid(g3));
					model.CreateDate = ecb_ClasscadreConfig.CreateDate;
					model.CreateUserId = ecb_ClasscadreConfig.CreateUserId;
					model.StudentId = new Guid(text2);
					this.bll_ClasscadreConfig.Update(model);
					arg2 = "修改成功";
				}
				DataTable value = this.bll_ClassCadre.GetClassCadreList(text).Tables[0];
				arg3 = JsonConvert.SerializeObject(value);
			}
			else
			{
				arg = "2";
				arg2 = "班级id有误！";
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s2);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0001371C File Offset: 0x0001191C
		private void AddClassPosition(HttpContext context)
		{
			string arg = "1";
			string arg2 = "添加成功";
			string arg3 = "1";
			string g = context.Request.QueryString["UserId"];
			string text = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			string text2 = context.Request.QueryString["CadreName"];
			string a = context.Request.QueryString["Status"];
			string g2 = context.Request.QueryString["CadreId"];
			if (!string.IsNullOrEmpty(text))
			{
				if (this.bll_ClassCadre.GetRecordCount(string.Concat(new string[]
				{
					"CadreName='",
					text2,
					"' and ClassId='",
					text,
					"'"
				})) > 0)
				{
					arg = "2";
					arg2 = "职务名称重复！";
				}
				else
				{
					ECB.API.Model.ecb_ClassCadre ecb_ClassCadre = new ECB.API.Model.ecb_ClassCadre();
					ecb_ClassCadre.Remark = "";
					ecb_ClassCadre.CreateDate = DateTime.Now;
					ecb_ClassCadre.CreateUserId = new Guid(g);
					ecb_ClassCadre.ColumnId = int.Parse(s);
					ecb_ClassCadre.ColumnPath = columnPath;
					ecb_ClassCadre.ClassId = new Guid(text);
					ecb_ClassCadre.CadreName = text2;
					if (this.bll_ClassCadre.GetRecordCount("ClassId='" + text + "'") < 9)
					{
						ecb_ClassCadre.OrderId = 9;
					}
					else
					{
						ecb_ClassCadre.OrderId = (int)this.bll_ClassCadre.GetList(1, "ClassId='" + text + "'", "OrderId desc").Tables[0].Rows[0]["OrderId"] + 1;
					}
					if (a == "0")
					{
						this.bll_ClassCadre.Add(ecb_ClassCadre);
					}
					else
					{
						ECB.API.Model.ecb_ClassCadre model = this.bll_ClassCadre.GetModel(new Guid(g2));
						model.CreateDate = ecb_ClassCadre.CreateDate;
						model.CreateUserId = ecb_ClassCadre.CreateUserId;
						model.CadreName = ecb_ClassCadre.CadreName;
						this.bll_ClassCadre.Update(model);
						arg2 = "修改成功";
					}
					DataTable value = this.bll_ClassCadre.GetClassCadreList(text).Tables[0];
					arg3 = JsonConvert.SerializeObject(value);
				}
			}
			else
			{
				arg = "2";
				arg2 = "班级id有误！";
			}
			string s2 = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s2);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00013A10 File Offset: 0x00011C10
		private void DelClassCadre(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["StudentId"];
			string text2 = context.Request.QueryString["CadreId"];
			string value = context.Request.QueryString["StudentName"];
			string text3 = context.Request.QueryString["ClassId"];
			if (!string.IsNullOrEmpty(text3))
			{
				actionResult.code = true;
				if (!string.IsNullOrEmpty(value))
				{
					if (!this.bll_ClasscadreConfig.Delete(new Guid(this.bll_ClasscadreConfig.GetList(1, string.Concat(new string[]
					{
						"StudentId='",
						text,
						"' and cadreId='",
						text2,
						"'"
					}), "ID").Tables[0].Rows[0]["ID"].ToString())))
					{
						actionResult.code = false;
						actionResult.msg = "删除班委失败";
					}
				}
				else if (!this.bll_ClassCadre.Delete(new Guid(text2)))
				{
					actionResult.code = false;
					actionResult.msg = "删除职务失败";
				}
				if (actionResult.code)
				{
					DataTable data = this.bll_ClassCadre.GetClassCadreList(text3).Tables[0];
					actionResult.data = data;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "班级Id有误！";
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

		// Token: 0x060000DA RID: 218 RVA: 0x00013BF8 File Offset: 0x00011DF8
		private void GetClassStudentList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			if (!string.IsNullOrEmpty(text))
			{
				DataSet list = new ECB.API.BLL.JC_StudentInfos().GetList("ClassId='" + text + "'");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<ecb_classcadre.CollapseEntity> list2 = new List<ecb_classcadre.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_classcadre.CollapseEntity item = new ecb_classcadre.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["StudentName"].ToString(),
							photo = dataRow["Photo"].ToString()
						};
						list2.Add(item);
					}
					actionResult.code = true;
					actionResult.data = list2;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获信息";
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

		// Token: 0x060000DB RID: 219 RVA: 0x00013DD4 File Offset: 0x00011FD4
		private void ClassInfo(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = "";
			string text = context.Request.Form["GradeId"];
			string text2 = context.Request.Form["UserName"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				DataTable dataTable = this.bll_ClassCadre.GetClassList(text, text2).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					arg3 = JsonConvert.SerializeObject(dataTable);
				}
				else
				{
					arg = "2";
					arg2 = "没有班级数据！";
				}
			}
			else
			{
				arg = "2";
				arg2 = "参数有误！";
			}
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg3);
			context.Response.Write(s);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00013EC0 File Offset: 0x000120C0
		private void IsHeadTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["UserName"];
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				DataTable dataTable = this.bll_ClassInfos.GetList(1, string.Concat(new string[]
				{
					"TeacherNo='",
					text2,
					"' and ID='",
					text,
					"'"
				}), "ID").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数有误！";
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00013FF0 File Offset: 0x000121F0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000057 RID: 87
		private ECB.API.BLL.ecb_ClassCadre bll_ClassCadre = new ECB.API.BLL.ecb_ClassCadre();

		// Token: 0x04000058 RID: 88
		private ECB.API.BLL.ecb_ClasscadreConfig bll_ClasscadreConfig = new ECB.API.BLL.ecb_ClasscadreConfig();

		// Token: 0x04000059 RID: 89
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x02000012 RID: 18
		private class CollapseEntity
		{
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060000DF RID: 223 RVA: 0x00014030 File Offset: 0x00012230
			// (set) Token: 0x060000E0 RID: 224 RVA: 0x00014047 File Offset: 0x00012247
			public string name { get; set; }

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00014050 File Offset: 0x00012250
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x00014067 File Offset: 0x00012267
			public string id { get; set; }

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x00014070 File Offset: 0x00012270
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x00014087 File Offset: 0x00012287
			public string photo { get; set; }

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x00014090 File Offset: 0x00012290
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x000140A7 File Offset: 0x000122A7
			public string path { get; set; }

			// Token: 0x0400005A RID: 90
			public List<ecb_classcadre.CollapseEntity> childs = new List<ecb_classcadre.CollapseEntity>();
		}
	}
}
