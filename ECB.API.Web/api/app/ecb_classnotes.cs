using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000016 RID: 22
	public class ecb_classnotes : IHttpHandler
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00015B44 File Offset: 0x00013D44
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetClassNoteList":
				this.GetClassNoteList(context);
				break;
			case "SelectGradeClass":
				this.SelectGradeClass(context);
				break;
			case "SaveNotes":
				this.SaveNotes(context);
				break;
			case "GetNoteDetail":
				this.GetNoteDetail(context);
				break;
			case "DelNote":
				this.DelNote(context);
				break;
			case "Getshcooltermifon":
				this.Getshcooltermifon(context);
				break;
			case "GetMyClassList":
				this.GetMyClassList(context);
				break;
			case "IsCreat":
				this.IsCreat(context);
				break;
			case "GetReadDetail":
				this.GetReadDetail(context);
				break;
			case "RemindAgain":
				this.RemindAgain(context);
				break;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00015CC8 File Offset: 0x00013EC8
		private void RemindAgain(HttpContext context)
		{
			string text = context.Request.QueryString["businessId"];
			ActionResult actionResult = new ActionResult();
			if (text != "")
			{
				if (new ECB.API.BLL.xy_app_msg_receive().RemindAgain(text))
				{
					actionResult.code = true;
					actionResult.msg = "提醒成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "提醒失败";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00015D58 File Offset: 0x00013F58
		private void GetReadDetail(HttpContext context)
		{
			string businessId = context.Request.QueryString["businessId"];
			string isread = context.Request.QueryString["isread"];
			ActionResult actionResult = new ActionResult();
			DataTable readDetail = new ECB.API.BLL.xy_app_msg_receive().GetReadDetail(businessId, isread);
			if (readDetail != null && readDetail.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = readDetail;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			actionResult.maxLenght = new ECB.API.BLL.xy_app_msg_receive().GetReadDetail(businessId, "0").Rows.Count;
			actionResult.pageCount = new ECB.API.BLL.xy_app_msg_receive().GetReadDetail(businessId, "1").Rows.Count;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00015E44 File Offset: 0x00014044
		private void IsCreat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["RoleLevel"];
			if (text.Contains(4.ToString()) || text.Contains(6.ToString()))
			{
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00015EC4 File Offset: 0x000140C4
		private void Getshcooltermifon(HttpContext context)
		{
			string s = context.Request.QueryString["SchoolColumnId"];
			string areaName = new ECB.API.BLL.BM_Areas().GetModel(int.Parse(s)).AreaName;
			string text = "[" + new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(s)).SchoolYear + "]" + new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(s)).TermName;
			context.Response.Write(string.Concat(new string[]
			{
				"{\"school\":\"",
				areaName,
				"\",\"term\":\"",
				text,
				"\"}"
			}));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00015F74 File Offset: 0x00014174
		private void DelNote(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			if (text != "null")
			{
				this.bll_classnote.Delete(new Guid(text));
			}
			context.Response.Write("{\"msg\":\"删除成功\"}");
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00015FD0 File Offset: 0x000141D0
		private void GetNoteDetail(HttpContext context)
		{
			string text = context.Request.Form["Id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_classnote.GetclassnoteList(1, "a.ID ='" + text + "'", "a.ID").Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("ReadCount");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["ReadCount"] = new ECB.API.BLL.xy_app_msg_receive().GetNoReadCount(dataRow["ID"].ToString()).ToString();
					}
				}
				IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
				{
					DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm':'ss"
				};
				context.Response.Write(JsonConvert.SerializeObject(dataTable, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0001612C File Offset: 0x0001432C
		private void SaveNotes(HttpContext context)
		{
			string text = context.Request.Form["SchoolColumnId"];
			string schoolColumnPath = context.Request.Form["SchoolColumnPath"];
			string str = context.Request.Form["TeacherNo"];
			string text2 = context.Request.Form["Id"];
			string text3 = context.Request.Form["title"];
			string noteContent = context.Request.Form["content"];
			string text4 = context.Request.Form["userId"];
			string text5 = context.Request.Form["gradeId"];
			string ids = context.Request.Form["ClassId"];
			string text6 = context.Request.Form["sendarea"];
			string text7 = context.Request.Form["isenable"];
			string arg = "1";
			if (new ECB.API.BLL.UserInfos().GetList("UserNo ='" + str + "'").Tables[0].Rows.Count == 0)
			{
				string arg2 = "当前用户不是教师,无权添加公告!";
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
			else if (new ECB.API.BLL.JC_TermInfos().GetList("SchoolColumnId=" + text + " and IsCurrentTerm=1").Tables[0].Rows.Count < 1)
			{
				string arg2 = "该学校没有当前学期";
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
			else
			{
				string arg2;
				if (text2 != "null")
				{
					this.model_classnote = this.bll_classnote.GetModel(new Guid(text2));
					this.model_classnote.NoteTitle = text3;
					this.model_classnote.NoteContent = noteContent;
					this.model_classnote.SendArea = text6;
					this.model_classnote.IsEnabled = true;
					if (text6.Contains('2') || text6.Contains('1') || text6 == "0")
					{
						this.model_classnote.IsRemind = true;
					}
					else
					{
						this.model_classnote.IsRemind = false;
					}
					if (this.bll_classnote.Update(this.model_classnote))
					{
						arg2 = "保存成功";
					}
					else
					{
						arg2 = "保存失败";
					}
				}
				else
				{
					this.model_classnote.ID = Guid.NewGuid();
					this.model_classnote.UserID = new Guid(text4);
					this.model_classnote.NoteContent = noteContent;
					this.model_classnote.NoteTitle = text3;
					this.model_classnote.NoteDate = new DateTime?(DateTime.Now);
					if (text6 == "0")
					{
						text6 = "1|2|3|";
					}
					this.model_classnote.SendArea = text6;
					this.model_classnote.IsEnabled = true;
					if (text6.Contains('2') || text6.Contains('1') || text6 == "0")
					{
						this.model_classnote.IsRemind = true;
					}
					else
					{
						this.model_classnote.IsRemind = false;
					}
					this.model_classnote.TermID = new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(text)).ID;
					this.model_classnote.Ids = ids;
					this.model_classnote.SchoolColumnID = new int?(Convert.ToInt32(text));
					this.model_classnote.SchoolColumnPath = schoolColumnPath;
					this.model_classnote.SchoolYear = new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(text)).SchoolYear;
					this.model_classnote.Creator = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text4)).CName;
					this.model_classnote.NoteType = new int?(3);
					this.model_classnote.SendType = 1;
					if (this.bll_classnote.Add(this.model_classnote))
					{
						if (this.model_classnote.IsRemind && this.model_classnote.IsEnabled)
						{
							ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
							xy_app_msg.businessId = this.model_classnote.ID.ToString();
							xy_app_msg.cateId = "02";
							xy_app_msg.catePath = "02";
							xy_app_msg.msg_content = "您收到了一条班级公告，请查看！";
							xy_app_msg.msg_title = text3;
							xy_app_msg.msg_type = new int?(2);
							xy_app_msg.receive_type = new int?(3);
							xy_app_msg.send_time = new DateTime?(DateTime.Now);
							xy_app_msg.send_userId = new Guid(text4);
							xy_app_msg.id = Guid.NewGuid();
							List<string> list = new List<string>();
							foreach (string g in this.model_classnote.Ids.Split(new char[]
							{
								','
							}))
							{
								if (text6.TrimEnd(new char[]
								{
									'|'
								}) == "2")
								{
									list = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyClassId(new Guid(g));
								}
								if (text6.TrimEnd(new char[]
								{
									'|'
								}) == "1")
								{
									list = new ECB.API.BLL.JC_Subjects().getTeacherIdsbyClassId(new Guid(g));
								}
								if (text6.TrimEnd(new char[]
								{
									'|'
								}) == "1|2|3")
								{
									list = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyClassId(new Guid(g));
									List<string> collection = new List<string>();
									collection = new ECB.API.BLL.JC_Subjects().getTeacherIdsbyClassId(new Guid(g));
									list.AddRange(collection);
									HashSet<string> collection2 = new HashSet<string>(list);
									list.Clear();
									list.AddRange(collection2);
								}
							}
							list.Remove(text4.ToLower());
							if (list.Count > 0)
							{
								xy_app_msg.receive_num = new int?(list.Count);
								new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/classnote-detail.html?id=" + this.model_classnote.ID.ToString(), "");
							}
						}
						arg2 = "保存成功";
					}
					else
					{
						arg2 = "保存失败";
					}
				}
				string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", arg, arg2);
				context.Response.Write(s);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00016868 File Offset: 0x00014A68
		private void SelectGradeClass(HttpContext context)
		{
			string s = context.Request.Form["ColumnId"];
			string teacherNo = context.Request.Form["TeacherNo"];
			string text = string.Empty;
			DataTable dataTable = new ECB.API.BLL.JC_Subjects().GetGradeByTeacher(int.Parse(s), teacherNo).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				text = "[";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text += "{";
					text = text + "\"id\":\"" + dataRow["ID"].ToString() + "\",";
					text = text + "\"text\":\"" + dataRow["GradeName"].ToString() + "\",";
					DataTable dataTable2 = new ECB.API.BLL.JC_Subjects().GetTeachClass(int.Parse(s), teacherNo, dataRow["ID"].ToString()).Tables[0];
					text += "\"children\":[";
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						text = text + "{\"id\":\"" + dataRow2["ID"].ToString() + "\",";
						text = text + "\"text\":\"" + dataRow2["ClassName"].ToString() + "\"},";
					}
					if (dataTable2.Rows.Count > 0)
					{
						text = text.Substring(0, text.Length - 1);
					}
					text += "]},";
				}
				text = text.Substring(0, text.Length - 1);
				text += "]";
			}
			context.Response.Write(text);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00016AEC File Offset: 0x00014CEC
		private void GetMyClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			string teacherNo = context.Request.QueryString["TeacherNo"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataSet gradeByTeacher = new ECB.API.BLL.JC_Subjects().GetGradeByTeacher(columnId, teacherNo);
				if (gradeByTeacher != null && gradeByTeacher.Tables.Count > 0 && gradeByTeacher.Tables[0].Rows.Count > 0)
				{
					List<ecb_classnotes.CollapseEntity> list = new List<ecb_classnotes.CollapseEntity>();
					foreach (object obj in gradeByTeacher.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						ecb_classnotes.CollapseEntity collapseEntity = new ecb_classnotes.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = text.ToString()
						};
						DataSet teachClass = new ECB.API.BLL.JC_Subjects().GetTeachClass(columnId, teacherNo, collapseEntity.id);
						if (teachClass != null && teachClass.Tables.Count > 0 && teachClass.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in teachClass.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								ecb_classnotes.CollapseEntity item = new ecb_classnotes.CollapseEntity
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
					actionResult.data = list;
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

		// Token: 0x0600010D RID: 269 RVA: 0x00016E10 File Offset: 0x00015010
		private void GetClassNoteList(HttpContext context)
		{
			string text = context.Request.QueryString["SchoolColumnId"];
			string text2 = context.Request.QueryString["TeacherNo"];
			string text3 = context.Request.QueryString["RoleLevel"];
			string a = context.Request.QueryString["SendOrRevice"];
			string text4 = string.Empty;
			if (text2 != "undefined" && text != "undefined")
			{
				string str = new ECB.API.BLL.JC_Subjects().GetTeachClassIdsNoSingle(int.Parse(text), text2, "");
				if (a != "")
				{
					if (a == "1")
					{
						text4 = " NoteType =3 and   Ids !='0' and ( select COUNT(1) from master.dbo.spt_values where type='p' and substring(','+''+Ids+'',number,1)=','and charindex(substring(''+Ids+'',number-1,charindex(',',''+Ids+''+',',number)-number + 2),','+'" + str + "')>0)>0";
						MembershipUser user = Membership.GetUser(text2);
						if (user != null)
						{
							string text5 = user.ProviderUserKey.ToString();
							text4 = text4 + " and a.UserID ='" + text5 + "'";
						}
					}
					else
					{
						if (text3.Contains(8.ToString()))
						{
							str = new ECB.API.BLL.JC_FamilyInfos().GetClassIdsNoSingle(new ECB.API.BLL.JC_TermInfos().GetCurTerm(int.Parse(text)).ID, text2);
						}
						text4 = " NoteType =3 and   Ids !='0' and ( select COUNT(1) from master.dbo.spt_values where type='p' and substring(','+''+Ids+'',number,1)=','and charindex(substring(''+Ids+'',number-1,charindex(',',''+Ids+''+',',number)-number + 2),','+'" + str + "')>0)>0";
						if (text3.Contains(6.ToString()))
						{
							MembershipUser user = Membership.GetUser(text2);
							if (user != null)
							{
								string text5 = user.ProviderUserKey.ToString();
								text4 = text4 + " and  a.UserID !='" + text5 + "'";
							}
						}
					}
				}
			}
			string text6 = "1";
			string text7 = "获取数据成功！";
			string orderField = "NoteDate DESC ";
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_SchoolNotes a LEFT JOIN  aspnet_Membership b ON a.UserID = b.UserId", pageSize, pageIndex, "a.*,b.Photo", text4, orderField, null).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("IsRead");
				dataTable.Columns.Add("ReadCount");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (text3.Contains(8.ToString()))
					{
						MembershipUser user = Membership.GetUser(text2);
						if (user != null)
						{
							string text5 = user.ProviderUserKey.ToString();
							Guid userId = new Guid(text5);
							dataRow["IsRead"] = new ECB.API.BLL.xy_app_msg_receive().GetReadStatus(dataRow["ID"].ToString(), userId);
						}
					}
					dataRow["ReadCount"] = new ECB.API.BLL.xy_app_msg_receive().GetNoReadCount(dataRow["ID"].ToString()).ToString();
				}
			}
			int recordCountApp = this.bll_classnote.GetRecordCountApp(text4);
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm "
			};
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"notes\":{2},\"count\":{3}}}", new object[]
			{
				text6,
				text7,
				JsonConvert.SerializeObject(dataTable, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}),
				recordCountApp
			});
			context.Response.Write(s);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00017230 File Offset: 0x00015430
		private string strWhere(DataTable data_where, string classids)
		{
			StringBuilder stringBuilder = new StringBuilder("NoteType =3 and   Ids !='0' and (select COUNT(1) from master.dbo.spt_values where type='p' and substring(','+''+Ids+'',number,1)=','and charindex(substring(''+Ids+'',number-1,charindex(',',''+Ids+''+',',number)-number + 2),','+'" + classids + "')>0)>0");
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["ClassID"].ToString() != "0")
				{
					stringBuilder.Append(" and a.ClassID=" + dataRow["ClassID"].ToString());
				}
				if (dataRow["GradeID"].ToString() != "0")
				{
					stringBuilder.Append(" and a.GradeID=" + dataRow["GradeID"].ToString());
				}
				if (!string.IsNullOrEmpty(dataRow["title"].ToString().Trim()))
				{
					stringBuilder.AppendFormat(" and charindex('{0}',a.NoteTitle)>0 ", DataSecurity.FilteSQLStrAll(dataRow["title"].ToString().Trim()));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00017390 File Offset: 0x00015590
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006C RID: 108
		private ECB.API.Model.JC_SchoolNotes model_classnote = new ECB.API.Model.JC_SchoolNotes();

		// Token: 0x0400006D RID: 109
		private ECB.API.BLL.JC_SchoolNotes bll_classnote = new ECB.API.BLL.JC_SchoolNotes();

		// Token: 0x0400006E RID: 110
		private string _type = "";

		// Token: 0x02000017 RID: 23
		private class CollapseEntity
		{
			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000111 RID: 273 RVA: 0x000173D0 File Offset: 0x000155D0
			// (set) Token: 0x06000112 RID: 274 RVA: 0x000173E7 File Offset: 0x000155E7
			public string name { get; set; }

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000113 RID: 275 RVA: 0x000173F0 File Offset: 0x000155F0
			// (set) Token: 0x06000114 RID: 276 RVA: 0x00017407 File Offset: 0x00015607
			public string id { get; set; }

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00017410 File Offset: 0x00015610
			// (set) Token: 0x06000116 RID: 278 RVA: 0x00017427 File Offset: 0x00015627
			public string parentId { get; set; }

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000117 RID: 279 RVA: 0x00017430 File Offset: 0x00015630
			// (set) Token: 0x06000118 RID: 280 RVA: 0x00017447 File Offset: 0x00015647
			public string path { get; set; }

			// Token: 0x0400006F RID: 111
			public List<ecb_classnotes.CollapseEntity> childs = new List<ecb_classnotes.CollapseEntity>();
		}
	}
}
