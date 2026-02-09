using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000045 RID: 69
	public class school_note : IHttpHandler
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00039694 File Offset: 0x00037894
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "GetDepts":
				this.GetDepts(context);
				break;
			case "GetGradeList":
				this.GetGradeList(context);
				break;
			case "GetClassList":
				this.GetClassList(context);
				break;
			case "getModel":
				this.GetSchoolNoteModel(context);
				break;
			case "add":
				this.AddSchoolNote(context);
				break;
			case "edit":
				this.EditSchoolNote(context);
				break;
			case "getList":
				this.GetSchoolNoteList(context);
				break;
			case "getViewList":
				this.GetSchoolNoteViewList(context);
				break;
			case "delete":
				this.DeleteSchoolNote(context);
				break;
			case "getTopList":
				this.GetTopSchoolNotes(context);
				break;
			case "getReadState":
				this.GetReadState(context);
				break;
			case "getReadDetail":
				this.GetReadDetail(context);
				break;
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00039834 File Offset: 0x00037A34
		private void GetReadState(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (empty != Guid.Empty)
			{
				ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
				actionResult.obj1 = xy_app_msg_receive.GetNoReadCount(empty.ToString());
				actionResult.obj2 = xy_app_msg_receive.GetReadedCount(empty.ToString());
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000398F0 File Offset: 0x00037AF0
		private void GetReadDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 10;
			int pageIndex = 1;
			string text = DataSecurity.FilteSQLStr(context.Request.QueryString["id"]);
			string arg = DataSecurity.FilteSQLStr(context.Request.QueryString["isread"]);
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
			if (!string.IsNullOrEmpty(text))
			{
				string showField = "c.UserId,isnull(c.CName,'未知') CName,c.Photo,CASE c.TeacherNo WHEN '' THEN '家长' ELSE '教师' END AS ident";
				string text4 = "xy_app_msg_receive a LEFT JOIN xy_app_msg b ON a.msgId = b.id LEFT JOIN aspnet_Membership c ON c.UserId = a.userId";
				string strWhere = string.Format("businessId = '{0}' AND a.isRead ={1}", text, arg);
				string orderField = "c.CName desc";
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
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00039A90 File Offset: 0x00037C90
		private void GetSchoolNoteModel(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.Model.JC_SchoolNotes model = this.bll_schoolNote.GetModel(empty);
				if (model != null)
				{
					actionResult.code = true;
					actionResult.data = model;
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

		// Token: 0x060002E9 RID: 745 RVA: 0x00039B68 File Offset: 0x00037D68
		private void AddSchoolNote(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["title"];
			string noteContent = context.Request.Form["content"];
			string creator = context.Request.Form["author"];
			string s = context.Request.Form["noteTypeCode"];
			string text3 = context.Request.Form["sendTypeCode"];
			string text4 = context.Request.Form["sendAreaCode"];
			string text5 = context.Request.Form["isEnable"];
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.BLL.JC_TermInfos jc_TermInfos = new ECB.API.BLL.JC_TermInfos();
				ECB.API.BLL.JC_TeacherDept jc_TeacherDept = new ECB.API.BLL.JC_TeacherDept();
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.BM_Areas model2 = bm_Areas.GetModel(model.ColumnID);
					if (model2.IsSchool > 0)
					{
						if (text3 == "6")
						{
							text3 = "1|2|3";
							text4 = "0";
						}
						else if (text4 == "")
						{
							text4 = "0";
						}
						else if (text3 == "1")
						{
							List<string> list = new List<string>();
							string[] array = text4.Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							foreach (string text6 in array)
							{
								ECB.API.Model.JC_Department model3 = this.bll_depts.GetModel(int.Parse(text6));
								if (model3 != null)
								{
									DataSet deptUsers = jc_TeacherDept.GetDeptUsers(model.ColumnID, model3.DeptPath);
									if (deptUsers != null && deptUsers.Tables.Count > 0 && deptUsers.Tables[0].Rows.Count > 0)
									{
										foreach (object obj in deptUsers.Tables[0].Rows)
										{
											DataRow dataRow = (DataRow)obj;
											if (!list.Contains(dataRow["UserId"].ToString()))
											{
												list.Add(dataRow["UserId"].ToString());
											}
										}
									}
								}
							}
							text4 = string.Join(",", list);
						}
						ECB.API.Model.JC_SchoolNotes jc_SchoolNotes = new ECB.API.Model.JC_SchoolNotes();
						jc_SchoolNotes.ID = Guid.NewGuid();
						jc_SchoolNotes.UserID = model.UserId;
						jc_SchoolNotes.NoteContent = noteContent;
						jc_SchoolNotes.NoteTitle = text2;
						jc_SchoolNotes.NoteDate = new DateTime?(DateTime.Now);
						jc_SchoolNotes.SchoolColumnID = new int?(model2.ColumnID);
						jc_SchoolNotes.SchoolColumnPath = model2.ColumnPath;
						jc_SchoolNotes.IsEnabled = text5.Equals("1");
						jc_SchoolNotes.IsRemind = true;
						jc_SchoolNotes.SendType = 1;
						jc_SchoolNotes.Creator = creator;
						jc_SchoolNotes.NoteType = new int?(int.Parse(s));
						jc_SchoolNotes.SendArea = text3;
						jc_SchoolNotes.Ids = text4;
						ECB.API.Model.JC_TermInfos curTerm = jc_TermInfos.GetCurTerm(model2.ColumnID);
						jc_SchoolNotes.TermID = curTerm.ID;
						jc_SchoolNotes.SchoolYear = curTerm.SchoolYear;
						if (this.bll_schoolNote.Add(jc_SchoolNotes))
						{
							actionResult.code = true;
							actionResult.msg = "发布成功";
							if (jc_SchoolNotes.IsEnabled)
							{
								ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
								xy_app_msg.businessId = jc_SchoolNotes.ID.ToString();
								xy_app_msg.cateId = "02";
								xy_app_msg.catePath = "02";
								xy_app_msg.msg_content = "您收到了一条学校" + ((jc_SchoolNotes.NoteType.Value == 1) ? "通知" : "公告") + "，请查看！";
								xy_app_msg.msg_title = text2;
								xy_app_msg.msg_type = new int?(2);
								xy_app_msg.receive_type = new int?(3);
								xy_app_msg.send_time = new DateTime?(DateTime.Now);
								xy_app_msg.send_userId = new Guid(text);
								xy_app_msg.id = Guid.NewGuid();
								List<string> list2 = new List<string>();
								if (text3 == "1|2|3")
								{
									list2 = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyColumnId(model.ColumnID);
									DataSet listCustom = new ECB.API.BLL.UserInfos().GetListCustom("a.ColumnId = " + model.ColumnID);
									if (listCustom != null && listCustom.Tables.Count > 0 && listCustom.Tables[0].Rows.Count > 0)
									{
										foreach (object obj2 in listCustom.Tables[0].Rows)
										{
											DataRow dataRow = (DataRow)obj2;
											if (dataRow["UserID"].ToString() != "")
											{
												list2.Add(dataRow["UserID"].ToString().ToLower() ?? "");
											}
										}
									}
									list2.Remove(text.ToLower());
									if (list2.Count > 0)
									{
										HashSet<string> collection = new HashSet<string>(list2);
										list2.Clear();
										list2.AddRange(collection);
										xy_app_msg.receive_num = new int?(list2.Count);
										new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list2, "/htmls/app-list/school-note-show.html?id=" + jc_SchoolNotes.ID.ToString(), "");
									}
								}
								else if (text4 == "0")
								{
									if (text3 == "1")
									{
										DataSet listCustom = new ECB.API.BLL.UserInfos().GetListCustom("a.ColumnId = " + model.ColumnID);
										if (listCustom != null && listCustom.Tables.Count > 0 && listCustom.Tables[0].Rows.Count > 0)
										{
											foreach (object obj3 in listCustom.Tables[0].Rows)
											{
												DataRow dataRow = (DataRow)obj3;
												if (dataRow["UserID"].ToString() != "")
												{
													list2.Add(dataRow["UserID"].ToString().ToLower() ?? "");
												}
											}
										}
										list2.Remove(text.ToLower());
										if (list2.Count > 0)
										{
											xy_app_msg.receive_num = new int?(list2.Count);
											new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list2, "/htmls/app-list/school-note-show.html?id=" + jc_SchoolNotes.ID.ToString(), "");
										}
									}
									else if (text3 == "2")
									{
										list2 = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyColumnId(model.ColumnID);
										list2.Remove(text.ToLower());
										if (list2.Count > 0)
										{
											xy_app_msg.receive_num = new int?(list2.Count);
											new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list2, "/htmls/app-list/school-note-show.html?id=" + jc_SchoolNotes.ID.ToString(), "");
										}
									}
								}
								else if (text3 == "1")
								{
									List<string> list = new List<string>();
									string[] array = text4.Split(new char[]
									{
										','
									}, StringSplitOptions.RemoveEmptyEntries);
									foreach (string text6 in array)
									{
										if (!list.Contains(text6))
										{
											list.Add(text6);
										}
									}
									list.Remove(text.ToLower());
									if (list.Count > 0)
									{
										xy_app_msg.receive_num = new int?(list.Count);
										new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "/htmls/app-list/school-note-show.html?id=" + jc_SchoolNotes.ID.ToString(), "");
									}
								}
								else if (text3 == "2")
								{
									foreach (string g in jc_SchoolNotes.Ids.Split(new char[]
									{
										','
									}))
									{
										list2 = new ECB.API.BLL.JC_StudentInfos().getprentsIdsbyGradeId(new Guid(g));
										list2.Remove(text.ToLower());
										if (list2.Count > 0)
										{
											xy_app_msg.receive_num = new int?(list2.Count);
											new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list2, "/htmls/app-list/school-note-show.html?id=" + jc_SchoolNotes.ID.ToString(), "");
										}
									}
								}
							}
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "发布失败";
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
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0003A6DC File Offset: 0x000388DC
		private void EditSchoolNote(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["ID"];
			string text2 = context.Request.Form["userId"];
			string noteTitle = context.Request.Form["title"];
			string noteContent = context.Request.Form["content"];
			string creator = context.Request.Form["author"];
			string s = context.Request.Form["noteTypeCode"];
			string text3 = context.Request.Form["isEnable"];
			DateTime now = DateTime.Now;
			DateTime now2 = DateTime.Now;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text))
			{
				ECB.API.BLL.aspnet_Membership aspnet_Membership = new ECB.API.BLL.aspnet_Membership();
				ECB.API.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(text2));
				ECB.API.Model.JC_SchoolNotes model2 = this.bll_schoolNote.GetModel(new Guid(text));
				if (model != null && model2 != null)
				{
					model2.NoteContent = noteContent;
					model2.NoteTitle = noteTitle;
					model2.IsEnabled = text3.Equals("1");
					model2.IsRemind = true;
					model2.SendType = 1;
					model2.Creator = creator;
					model2.NoteType = new int?(int.Parse(s));
					if (this.bll_schoolNote.Update(model2))
					{
						actionResult.code = true;
						actionResult.msg = "修改成功";
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "修改失败";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0003A8C0 File Offset: 0x00038AC0
		private void GetSchoolNoteList(HttpContext context)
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
				string showField = "a.*,b.CName";
				string text4 = "JC_SchoolNotes a left join aspnet_Membership b on a.UserID=b.UserId";
				string strWhere = "SchoolColumnID=" + num2 + " and a.NoteType in (1,2)";
				string orderField = "a.NoteDate desc";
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

		// Token: 0x060002EC RID: 748 RVA: 0x0003AA78 File Offset: 0x00038C78
		private void GetTopSchoolNotes(HttpContext context)
		{
			int top = 10;
			ActionResult actionResult = new ActionResult();
			string roleLevel = context.Request.QueryString["roleLevel"];
			string userId = context.Request.QueryString["userId"];
			string studentId = context.Request.QueryString["studentId"];
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["top"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out top);
			}
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string topViewWhere = this.GetTopViewWhere(roleLevel, userId, studentId);
				DataTable dataTable = this.bll_schoolNote.GetList(top, topViewWhere, "NoteDate desc").Tables[0];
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

		// Token: 0x060002ED RID: 749 RVA: 0x0003ABF0 File Offset: 0x00038DF0
		private void GetSchoolNoteViewList(HttpContext context)
		{
			int num = 0;
			int top = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["roleLevel"];
			string text3 = context.Request.QueryString["userId"];
			string studentId = context.Request.QueryString["studentId"];
			string text4 = context.Request.QueryString["columnId"];
			string text5 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text5) && text5 != "0")
			{
				int.TryParse(text5, out top);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				int.TryParse(text4, out num);
			}
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3) && num > 0)
			{
				string text6 = this.GetViewWhere(text2, text3, studentId);
				DateTime dateTime = DateTime.Now.AddHours(1.0);
				Guid empty = Guid.Empty;
				if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
				{
					ECB.API.Model.JC_SchoolNotes model = this.bll_schoolNote.GetModel(empty);
					if (model != null && model.NoteDate != null)
					{
						dateTime = model.NoteDate.Value;
					}
				}
				object obj = text6;
				text6 = string.Concat(new object[]
				{
					obj,
					" and NoteDate<=cast('",
					dateTime.ToString("yyyy-MM-dd HH:mm:ss:fff"),
					"' as datetime) and ID<>'",
					empty,
					"'"
				});
				string filedOrder = "NoteDate desc";
				DataTable dataTable = this.bll_schoolNote.GetList(top, text6, filedOrder).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
					dataTable.Columns.Add("isRead");
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						dataRow["isRead"] = xy_app_msg_receive.GetReadStatus(dataRow["ID"].ToString(), new Guid(text3));
					}
					actionResult.data = dataTable;
					actionResult.code = true;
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

		// Token: 0x060002EE RID: 750 RVA: 0x0003AF14 File Offset: 0x00039114
		private string GetViewWhere(string roleLevel, string userId, string studentId)
		{
			StringBuilder stringBuilder = new StringBuilder("IsEnabled=1 ");
			if (roleLevel.Contains(8.ToString()) && !string.IsNullOrEmpty(studentId))
			{
				ECB.API.Model.JC_StudentInfos model = this.bll_studentInfos.GetModel(new Guid(studentId));
				if (model == null)
				{
					stringBuilder.Append(" and 1=2");
				}
				else
				{
					stringBuilder.AppendFormat(" and ((CHARINDEX('2',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0') and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('2',SendArea)>0 ))", model.GradeID, model.ColumnId, model.ColumnPath);
				}
			}
			else if (roleLevel.Contains(7.ToString()))
			{
				ECB.API.Model.JC_StudentInfos model = this.bll_studentInfos.GetModel(new Guid(userId));
				if (model == null)
				{
					stringBuilder.Append(" and 1=2");
				}
				else
				{
					stringBuilder.AppendFormat(" and ((CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0')  and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('3',SendArea)>0 ))", model.GradeID, model.ColumnId, model.ColumnPath);
				}
			}
			else
			{
				ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(userId));
				stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('1',SendArea)>0 ))", model2.ColumnID, model2.ColumnPath, model2.UserId);
			}
			stringBuilder.Append(" and NoteType in (1,2)");
			return stringBuilder.ToString();
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0003B078 File Offset: 0x00039278
		private string GetTopViewWhere(string roleLevel, string userId, string studentId)
		{
			StringBuilder stringBuilder = new StringBuilder("IsEnabled=1 ");
			if (roleLevel.Contains(8.ToString()) && !string.IsNullOrEmpty(studentId))
			{
				ECB.API.Model.JC_StudentInfos model = this.bll_studentInfos.GetModel(new Guid(studentId));
				if (model == null)
				{
					stringBuilder.Append(" and 1=2");
				}
				else
				{
					stringBuilder.AppendFormat(" and ((CHARINDEX('2',SendArea)>0 and (CHARINDEX('{0}',Ids)>0 or Ids='0') and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('2',SendArea)>0 ))", model.ClassID, model.ColumnId, model.ColumnPath);
				}
			}
			else if (roleLevel.Contains(7.ToString()))
			{
				ECB.API.Model.JC_StudentInfos model = this.bll_studentInfos.GetModel(new Guid(userId));
				if (model == null)
				{
					stringBuilder.Append(" and 1=2");
				}
				else
				{
					stringBuilder.AppendFormat(" and ((CHARINDEX('3',SendArea)>0 and (CHARINDEX('{0}',Ids)>0)  and SchoolColumnID={1} and SendType='1')\r\n                    or ('{2}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('3',SendArea)>0 ))", model.ClassID, model.ColumnId, model.ColumnPath);
				}
			}
			else
			{
				ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(userId));
				stringBuilder.AppendFormat(" and ((SchoolColumnID='{0}' and SendType='1' and CHARINDEX('1',SendArea)>0 and (CHARINDEX('{2}',Ids)>0 or Ids='0')) or ('{1}'  LIKE (rtrim([SchoolColumnPath])+'|%') and SendType ='3' and  CHARINDEX('1',SendArea)>0 ))", model2.ColumnID, model2.ColumnPath, model2.UserId);
				stringBuilder.Append(" and NoteType in (1,2)");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0003B1DC File Offset: 0x000393DC
		private void DeleteSchoolNote(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.QueryString["id"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				if (this.bll_schoolNote.Delete(empty))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0003B288 File Offset: 0x00039488
		private void GetDepts(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataSet list = this.bll_depts.GetList(columnId, 0);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<school_note.CollapseEntity> list2 = new List<school_note.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						school_note.CollapseEntity collapseEntity = new school_note.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["DeptName"].ToString(),
							parentId = dataRow["ParentId"].ToString()
						};
						this.GetChildDepts(collapseEntity, columnId);
						list2.Add(collapseEntity);
					}
					actionResult.code = true;
					actionResult.data = list2;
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

		// Token: 0x060002F2 RID: 754 RVA: 0x0003B478 File Offset: 0x00039678
		private void GetGradeList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataSet gradeBySchoolId = this.bll_grades.GetGradeBySchoolId(num.ToString());
				if (gradeBySchoolId != null && gradeBySchoolId.Tables.Count > 0 && gradeBySchoolId.Tables[0].Rows.Count > 0)
				{
					List<school_note.CollapseEntity> list = new List<school_note.CollapseEntity>();
					foreach (object obj in gradeBySchoolId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						school_note.CollapseEntity item = new school_note.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = text.ToString()
						};
						list.Add(item);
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

		// Token: 0x060002F3 RID: 755 RVA: 0x0003B658 File Offset: 0x00039858
		private void GetClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DataSet gradeBySchoolId = this.bll_grades.GetGradeBySchoolId(num.ToString());
				if (gradeBySchoolId != null && gradeBySchoolId.Tables.Count > 0 && gradeBySchoolId.Tables[0].Rows.Count > 0)
				{
					List<school_note.CollapseEntity> list = new List<school_note.CollapseEntity>();
					foreach (object obj in gradeBySchoolId.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						school_note.CollapseEntity collapseEntity = new school_note.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = text.ToString()
						};
						DataSet list2 = this.bll_class.GetList("GradeId='" + collapseEntity.id + "'");
						if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in list2.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								school_note.CollapseEntity item = new school_note.CollapseEntity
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

		// Token: 0x060002F4 RID: 756 RVA: 0x0003B978 File Offset: 0x00039B78
		private void GetChildDepts(school_note.CollapseEntity model, int columnId)
		{
			DataSet list = this.bll_depts.GetList(columnId, int.Parse(model.id));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					school_note.CollapseEntity collapseEntity = new school_note.CollapseEntity
					{
						id = dataRow["ID"].ToString(),
						name = dataRow["DeptName"].ToString(),
						parentId = dataRow["ParentId"].ToString()
					};
					this.GetChildDepts(collapseEntity, columnId);
					model.childs.Add(collapseEntity);
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0003BAA4 File Offset: 0x00039CA4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000155 RID: 341
		private ECB.API.BLL.JC_StudentInfos bll_studentInfos = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x04000156 RID: 342
		private ECB.API.BLL.JC_SchoolNotes bll_schoolNote = new ECB.API.BLL.JC_SchoolNotes();

		// Token: 0x04000157 RID: 343
		private ECB.API.BLL.JC_Department bll_depts = new ECB.API.BLL.JC_Department();

		// Token: 0x04000158 RID: 344
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x04000159 RID: 345
		private ECB.API.BLL.JC_ClassInfos bll_class = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x02000046 RID: 70
		private class CollapseEntity
		{
			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060002F7 RID: 759 RVA: 0x0003BAF8 File Offset: 0x00039CF8
			// (set) Token: 0x060002F8 RID: 760 RVA: 0x0003BB0F File Offset: 0x00039D0F
			public string name { get; set; }

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060002F9 RID: 761 RVA: 0x0003BB18 File Offset: 0x00039D18
			// (set) Token: 0x060002FA RID: 762 RVA: 0x0003BB2F File Offset: 0x00039D2F
			public string id { get; set; }

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060002FB RID: 763 RVA: 0x0003BB38 File Offset: 0x00039D38
			// (set) Token: 0x060002FC RID: 764 RVA: 0x0003BB4F File Offset: 0x00039D4F
			public string parentId { get; set; }

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060002FD RID: 765 RVA: 0x0003BB58 File Offset: 0x00039D58
			// (set) Token: 0x060002FE RID: 766 RVA: 0x0003BB6F File Offset: 0x00039D6F
			public string path { get; set; }

			// Token: 0x0400015A RID: 346
			public List<school_note.CollapseEntity> childs = new List<school_note.CollapseEntity>();
		}
	}
}
