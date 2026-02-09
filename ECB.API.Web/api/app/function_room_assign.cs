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
	// Token: 0x0200002C RID: 44
	public class function_room_assign : IHttpHandler
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00026518 File Offset: 0x00024718
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "functionRoomInfo":
					this.functionRoomInfo(context);
					break;
				case "functionRoomAssign":
					this.functionRoomAssign(context);
					break;
				case "functionRoomRecordByClassId":
					this.functionRoomRecordByClassId(context);
					break;
				case "TimeTableInfo":
					this.TimeTableInfo(context);
					break;
				case "delFunctionSubject":
					this.delFunctionSubject(context);
					break;
				case "getClassInfo":
					this.getClassInfo(context);
					break;
				case "getHeadClassInfo":
					this.getHeadClassInfo(context);
					break;
				}
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0002663C File Offset: 0x0002483C
		private void functionRoomInfo(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			int num2;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num2))
			{
				string showField = "a.*,b.StaTime,b.EndTime,b.WeekDay,b.Number,c.ClassName,d.DictText";
				string text4 = "ecb_FunctionRoom a left join ecb_FunctionSubject b ";
				text4 += "on a.ID=b.RoomId and b.StaTime=(select top 1 v.StaTime from ecb_FunctionSubject v where v.RoomId = b.RoomId and((v.StaTime <= GETDATE() and v.EndTime >= GETDATE())or v.StaTime > GETDATE()) order by v.StaTime) ";
				text4 += "left join JC_ClassInfos c on b.ClassId=c.ID ";
				text4 += "left join Site_Dictionary d on d.DictTypeId=28 and b.SubjectCode = d.DictValue ";
				string strWhere = "a.ColumnId=" + num2;
				string orderField = "b.RoomId,b.StaTime";
				int count = GetRecordByPageOrder.GetCount(text4, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text4, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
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

		// Token: 0x06000208 RID: 520 RVA: 0x0002681C File Offset: 0x00024A1C
		private void functionRoomAssign(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string g = context.Request.QueryString["ID"];
			string g2 = context.Request.QueryString["ClassId"];
			string s = context.Request.QueryString["DateBtnStart"];
			string s2 = context.Request.QueryString["DateBtnEnd"];
			string subjectCode = context.Request.QueryString["SubjectCode"];
			string s3 = context.Request.QueryString["WeekDay"];
			string s4 = context.Request.QueryString["Number"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					ECB.API.Model.ecb_FunctionSubject ecb_FunctionSubject = new ECB.API.Model.ecb_FunctionSubject();
					ecb_FunctionSubject.ID = Guid.NewGuid();
					ecb_FunctionSubject.ColumnId = model2.ColumnID;
					ecb_FunctionSubject.ColumnPath = model2.ColumnPath;
					ecb_FunctionSubject.RoomId = new Guid(g);
					ecb_FunctionSubject.ClassId = new Guid(g2);
					ecb_FunctionSubject.SubjectCode = subjectCode;
					ecb_FunctionSubject.StaTime = DateTime.Parse(s);
					ecb_FunctionSubject.EndTime = DateTime.Parse(s2);
					ecb_FunctionSubject.CreateUserId = new Guid(text);
					ecb_FunctionSubject.CreateTime = DateTime.Now;
					ecb_FunctionSubject.WeekDay = int.Parse(s3);
					ecb_FunctionSubject.Number = int.Parse(s4);
					if (this.bll_FunctionSubject.Add(ecb_FunctionSubject))
					{
						actionResult.code = true;
						actionResult.msg = "指定成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "指定失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00026A68 File Offset: 0x00024C68
		private void getClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["columnId"];
			string teacherNo = context.Request.Form["UserName"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataSet gradeInfo = this.bll_FunctionSubject.getGradeInfo(teacherNo, schoolColumnId);
				if (gradeInfo != null && gradeInfo.Tables.Count > 0 && gradeInfo.Tables[0].Rows.Count > 0)
				{
					List<function_room_assign.CollapseEntity> list = new List<function_room_assign.CollapseEntity>();
					foreach (object obj in gradeInfo.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						function_room_assign.CollapseEntity collapseEntity = new function_room_assign.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = text.ToString()
						};
						DataSet classInfo = this.bll_FunctionSubject.getClassInfo(teacherNo, schoolColumnId, collapseEntity.id);
						if (classInfo != null && classInfo.Tables.Count > 0 && classInfo.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in classInfo.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								function_room_assign.CollapseEntity item = new function_room_assign.CollapseEntity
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
					actionResult.code = true;
					actionResult.obj = list;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到年级信息";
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

		// Token: 0x0600020A RID: 522 RVA: 0x00026D74 File Offset: 0x00024F74
		private void getHeadClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["UserName"];
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataTable dataTable = this.bll_FunctionSubject.getHeadClassInfo(text2, num).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
					dataTable = this.bll_ClassInfos.GetClassAndGradeBySchoolId(num.ToString(), 1, string.Concat(new object[]
					{
						"and b.ID in(select ClassID from JC_Subjects a where TeacherNo='",
						text2,
						"' and a.StatusCode=1 and a.TermID=(select ID from JC_TermInfos where IsCurrentTerm=1 and SchoolColumnId=",
						num,
						"))"
					})).Tables[0];
					if (dataTable.Rows.Count <= 0)
					{
						dataTable = this.bll_ClassInfos.GetClassAndGradeBySchoolId(num.ToString(), 1, "").Tables[0];
					}
					actionResult.obj = ((dataTable.Rows.Count > 0) ? dataTable : null);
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

		// Token: 0x0600020B RID: 523 RVA: 0x00026F18 File Offset: 0x00025118
		private void functionRoomRecordByClassId(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ClassId"];
			string text2 = context.Request.QueryString["SubjectCode"];
			string text3 = context.Request.QueryString["columnId"];
			string text4 = context.Request.QueryString["pageSize"];
			string text5 = context.Request.QueryString["page"];
			string arg = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text4) && text4 != "0")
			{
				int.TryParse(text4, out num);
			}
			if (!string.IsNullOrEmpty(text5) && text5 != "0")
			{
				int.TryParse(text5, out pageIndex);
			}
			int num2;
			if (!string.IsNullOrEmpty(text3) && int.TryParse(text3, out num2))
			{
				string showField = "a.*,b.StaTime,b.EndTime,b.WeekDay,b.Number,b.ID AS functionSubjectId,c.ClassName,d.DictText ,case when b.StaTime > GETDATE() then 1 else 0 end as isgt";
				string text6 = "ecb_FunctionRoom a left join ecb_FunctionSubject b on a.ID = b.RoomId ";
				text6 += "left join JC_ClassInfos c on b.ClassId=c.ID ";
				text6 += "left join Site_Dictionary d on d.DictTypeId=28 and b.SubjectCode = d.DictValue ";
				string text7 = "c.ID='" + text + "'";
				if (text2 != "")
				{
					text2 = "";
					string strWhere = string.Format(" 1=1 and TeacherNo=(select UserNo from UserInfos where UserID = '{0}') and a.ClassID = '{1}' ", arg, text);
					DataTable dataTable = this.bll_ClassInfos.GetSubjectsList(strWhere).Tables[0];
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						text2 = text2 + dataTable.Rows[i]["SubjectCode"].ToString() + ",";
					}
					text2 = text2.Substring(0, text2.Length - 1);
					text7 = text7 + " and b.SubjectCode in(" + text2 + ") ";
				}
				string orderField = "b.StaTime desc";
				int count = GetRecordByPageOrder.GetCount(text6, text7, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable2 = GetRecordByPageOrder.GetList(text6, num, pageIndex, showField, text7, orderField, null).Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					actionResult.data = dataTable2;
					actionResult.pageCount = pageCount;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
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

		// Token: 0x0600020C RID: 524 RVA: 0x000271F0 File Offset: 0x000253F0
		private void TimeTableInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string teacherId = context.Request.QueryString["userId"];
			string text = context.Request.QueryString["columnId"];
			string s = context.Request.QueryString["weekday"];
			string roomId = context.Request.QueryString["ID"];
			string staTime = context.Request.QueryString["StaTime"];
			string endTime = context.Request.QueryString["EndTime"];
			string classId = context.Request.QueryString["ClassId"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataTable dataTable = this.bll_FunctionSubject.TimeTableInfo(roomId, schoolColumnId, teacherId, int.Parse(s), staTime, endTime, classId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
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

		// Token: 0x0600020D RID: 525 RVA: 0x00027360 File Offset: 0x00025560
		private void delFunctionSubject(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string g = context.Request.QueryString["ID"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					if (this.bll_FunctionSubject.Delete(new Guid(g)))
					{
						actionResult.code = true;
						actionResult.msg = "撤销成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "撤销失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "权限不足";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00027464 File Offset: 0x00025664
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000F0 RID: 240
		private ECB.API.BLL.ecb_FunctionSubject bll_FunctionSubject = new ECB.API.BLL.ecb_FunctionSubject();

		// Token: 0x040000F1 RID: 241
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040000F2 RID: 242
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x0200002D RID: 45
		private class CollapseEntity
		{
			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000210 RID: 528 RVA: 0x000274A4 File Offset: 0x000256A4
			// (set) Token: 0x06000211 RID: 529 RVA: 0x000274BB File Offset: 0x000256BB
			public string name { get; set; }

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000212 RID: 530 RVA: 0x000274C4 File Offset: 0x000256C4
			// (set) Token: 0x06000213 RID: 531 RVA: 0x000274DB File Offset: 0x000256DB
			public string id { get; set; }

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000214 RID: 532 RVA: 0x000274E4 File Offset: 0x000256E4
			// (set) Token: 0x06000215 RID: 533 RVA: 0x000274FB File Offset: 0x000256FB
			public string parentId { get; set; }

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000216 RID: 534 RVA: 0x00027504 File Offset: 0x00025704
			// (set) Token: 0x06000217 RID: 535 RVA: 0x0002751B File Offset: 0x0002571B
			public string path { get; set; }

			// Token: 0x040000F3 RID: 243
			public List<function_room_assign.CollapseEntity> childs = new List<function_room_assign.CollapseEntity>();
		}
	}
}
