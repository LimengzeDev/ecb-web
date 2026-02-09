using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000002 RID: 2
	public class abnormal_pushuser : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "Getabnormaluser":
				this.Getabnormaluser(context);
				break;
			case "Deluser":
				this.Deluser(context);
				break;
			case "GetDetailUsers":
				this.GetDetailUsers(context);
				break;
			case "SaveUser":
				this.SaveUser(context);
				break;
			case "SelectGrade":
				this.SelectGrade(context);
				break;
			case "GetDeptuser":
				this.GetDeptusers(context);
				break;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002164 File Offset: 0x00000364
		private void GetDeptusers(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["ColumnId"];
			string where = context.Request.QueryString["where"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataSet teacherDeptList = this.bll_depts.GetTeacherDeptList(columnId, 0, where);
				if (teacherDeptList != null && teacherDeptList.Tables.Count > 0 && teacherDeptList.Tables[0].Rows.Count > 0)
				{
					List<abnormal_pushuser.CollapseEntity> list = new List<abnormal_pushuser.CollapseEntity>();
					foreach (object obj in teacherDeptList.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						abnormal_pushuser.CollapseEntity collapseEntity = new abnormal_pushuser.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["DeptName"].ToString(),
							parentId = dataRow["ParentId"].ToString()
						};
						DataSet listByDeptId = new ECB.API.BLL.JC_TeacherDept().GetListByDeptId(collapseEntity.id);
						if (listByDeptId != null && listByDeptId.Tables.Count > 0 && listByDeptId.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in listByDeptId.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								abnormal_pushuser.CollapseEntity item = new abnormal_pushuser.CollapseEntity
								{
									id = dataRow2["UserID"].ToString(),
									name = dataRow2["TName"].ToString(),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(item);
							}
						}
						this.GetChildDepts(collapseEntity, columnId);
						list.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.data = list;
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

		// Token: 0x06000003 RID: 3 RVA: 0x000024A0 File Offset: 0x000006A0
		private void SelectGrade(HttpContext context)
		{
			string schoolId = context.Request.QueryString["ColumnId"];
			string text = string.Empty;
			text = "[";
			DataTable dataTable = this.bll_grades.GetGradeBySchoolId(schoolId).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text += "{";
				text = text + "\"id\":\"" + dataRow["GradeCode"].ToString() + "\",";
				text = text + "\"text\":\"" + dataRow["GradeName"].ToString() + "\"";
				text += "},";
			}
			text = text.Substring(0, text.Length - 1);
			text += "]";
			context.Response.Write(text);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000025C8 File Offset: 0x000007C8
		private void SaveUser(HttpContext context)
		{
			string s = context.Request.Form["ColumnId"];
			string columnPath = context.Request.Form["ColumnPath"];
			string userId = context.Request.Form["UserId"];
			string gradeCode = context.Request.Form["GradeCode"];
			string text = context.Request.Form["Id"];
			if (text != "null")
			{
				this.model_pushuser = this.bll_pusher.GetModel(new Guid(text));
				if (this.model_pushuser != null)
				{
					this.model_pushuser.GradeCode = gradeCode;
					this.model_pushuser.UserId = userId;
				}
				if (this.bll_pusher.Update(this.model_pushuser))
				{
					context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
				}
				else
				{
					context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
				}
			}
			else
			{
				this.model_pushuser = this.bll_pusher.GetModelbygrade(gradeCode);
				if (this.model_pushuser != null)
				{
					context.Response.Write("{\"code\":\"0\",\"msg\":\"该年级已存在记录，如要新增请删除原纪录，修改人员请编辑！\"}");
				}
				else
				{
					this.model_pushuser.GradeCode = gradeCode;
					this.model_pushuser.UserId = userId;
					this.model_pushuser.ColumnId = int.Parse(s);
					this.model_pushuser.ColumnPath = columnPath;
					this.model_pushuser.TypeId = new int?(0);
					if (this.bll_pusher.Add(this.model_pushuser))
					{
						context.Response.Write("{\"code\":\"1\",\"msg\":\"保存成功\"}");
					}
					else
					{
						context.Response.Write("{\"code\":\"0\",\"msg\":\"保存失败\"}");
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027B4 File Offset: 0x000009B4
		private void GetDetailUsers(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_pusher.GetList(1, "ID ='" + text + "'", "ID").Tables[0];
				string text2 = "";
				dataTable.Columns.Add("GradeName");
				dataTable.Columns.Add("Names");
				ECB.API.Model.JC_GradeInfos grade = new ECB.API.BLL.JC_GradeInfos().GetGrade(int.Parse(dataTable.Rows[0]["ColumnId"].ToString()), dataTable.Rows[0]["GradeCode"].ToString());
				if (grade != null)
				{
					dataTable.Rows[0]["GradeName"] = grade.GradeName;
				}
				string[] array = dataTable.Rows[0]["UserId"].ToString().TrimEnd(new char[]
				{
					'|'
				}).Split(new char[]
				{
					'|'
				});
				foreach (string text3 in array)
				{
					if (text3 != "")
					{
						ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text3));
						if (model != null)
						{
							text2 = text2 + model.CName + ",";
						}
					}
				}
				text2 = text2.TrimEnd(new char[]
				{
					','
				});
				dataTable.Rows[0]["Names"] = text2;
				context.Response.Write(JsonConvert.SerializeObject(dataTable));
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000029A8 File Offset: 0x00000BA8
		private void Deluser(HttpContext context)
		{
			string g = context.Request.QueryString["Id"];
			this.model_pushuser = this.bll_pusher.GetModel(new Guid(g));
			string str;
			if (this.model_pushuser != null)
			{
				this.bll_pusher.Delete(new Guid(g));
				str = "1";
			}
			else
			{
				str = "0";
			}
			context.Response.Write("{\"code\":\"" + str + "\"}");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002A38 File Offset: 0x00000C38
		private void Getabnormaluser(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string text2 = "1";
			string text3 = "获取数据成功！";
			string orderField = "a.GradeCode";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			string strWhere = string.Concat(new string[]
			{
				" ColumnId =",
				text,
				" and TypeId = 0  AND  b.SchoolYear IN (SELECT JC_TermInfos.SchoolYear FROM JC_TermInfos WHERE IsCurrentTerm =1 AND SchoolColumnId = ",
				text,
				")"
			});
			DataTable dataTable = GetRecordByPageOrder.GetList("ecb_PushUser a left join JC_GradeInfos b on a.GradeCode = b.GradeCode and a.ColumnId = b.SchoolColumnId", pageSize, pageIndex, "a.*,b.GradeName ", strWhere, orderField, null).Tables[0];
			dataTable.Columns.Add("Names");
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text4 = "";
					string[] array = dataRow["UserId"].ToString().TrimEnd(new char[]
					{
						'|'
					}).Split(new char[]
					{
						'|'
					});
					foreach (string text5 in array)
					{
						if (text5 != "")
						{
							ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text5));
							if (model != null)
							{
								text4 = text4 + model.CName + ",";
							}
						}
					}
					text4 = text4.TrimEnd(new char[]
					{
						','
					});
					dataRow["Names"] = text4;
				}
			}
			int recordCount = this.bll_pusher.GetRecordCount(" ColumnId =" + text + " and TypeId = 0");
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"datas\":{2},\"count\":{3}}}", new object[]
			{
				text2,
				text3,
				JsonConvert.SerializeObject(dataTable),
				recordCount
			});
			context.Response.Write(s);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002CE8 File Offset: 0x00000EE8
		private void GetChildDepts(abnormal_pushuser.CollapseEntity model, int columnId)
		{
			DataSet teacherDeptList = this.bll_depts.GetTeacherDeptList(columnId, int.Parse(model.id), string.Empty);
			if (teacherDeptList != null && teacherDeptList.Tables.Count > 0 && teacherDeptList.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherDeptList.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					abnormal_pushuser.CollapseEntity collapseEntity = new abnormal_pushuser.CollapseEntity
					{
						id = dataRow["ID"].ToString(),
						name = dataRow["DeptName"].ToString(),
						parentId = dataRow["ParentId"].ToString()
					};
					DataSet listByDeptId = new ECB.API.BLL.JC_TeacherDept().GetListByDeptId(collapseEntity.id);
					if (listByDeptId != null && listByDeptId.Tables.Count > 0 && listByDeptId.Tables[0].Rows.Count > 0)
					{
						foreach (object obj2 in listByDeptId.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							abnormal_pushuser.CollapseEntity item = new abnormal_pushuser.CollapseEntity
							{
								id = dataRow2["UserID"].ToString(),
								name = dataRow2["TName"].ToString(),
								parentId = collapseEntity.id
							};
							collapseEntity.childs.Add(item);
						}
					}
					this.GetChildDepts(collapseEntity, columnId);
					model.childs.Add(collapseEntity);
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002F48 File Offset: 0x00001148
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private ECB.API.Model.ecb_PushUser model_pushuser = new ECB.API.Model.ecb_PushUser();

		// Token: 0x04000002 RID: 2
		private ECB.API.BLL.ecb_PushUser bll_pusher = new ECB.API.BLL.ecb_PushUser();

		// Token: 0x04000003 RID: 3
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000004 RID: 4
		private ECB.API.BLL.JC_Department bll_depts = new ECB.API.BLL.JC_Department();

		// Token: 0x04000005 RID: 5
		private string _type = "";

		// Token: 0x02000003 RID: 3
		private class CollapseEntity
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600000B RID: 11 RVA: 0x00002F9C File Offset: 0x0000119C
			// (set) Token: 0x0600000C RID: 12 RVA: 0x00002FB3 File Offset: 0x000011B3
			public string name { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x0600000D RID: 13 RVA: 0x00002FBC File Offset: 0x000011BC
			// (set) Token: 0x0600000E RID: 14 RVA: 0x00002FD3 File Offset: 0x000011D3
			public string id { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x0600000F RID: 15 RVA: 0x00002FDC File Offset: 0x000011DC
			// (set) Token: 0x06000010 RID: 16 RVA: 0x00002FF3 File Offset: 0x000011F3
			public string parentId { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000011 RID: 17 RVA: 0x00002FFC File Offset: 0x000011FC
			// (set) Token: 0x06000012 RID: 18 RVA: 0x00003013 File Offset: 0x00001213
			public string path { get; set; }

			// Token: 0x04000006 RID: 6
			public List<abnormal_pushuser.CollapseEntity> childs = new List<abnormal_pushuser.CollapseEntity>();
		}
	}
}
