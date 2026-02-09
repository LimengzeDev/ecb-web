using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000106 RID: 262
	public class GetSchoolNotes : IHttpHandler
	{
		// Token: 0x060006F3 RID: 1779 RVA: 0x00095A1C File Offset: 0x00093C1C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["notetype"]) && !string.IsNullOrEmpty(context.Request["schoolid"]))
			{
				this.schoolid = context.Request["schoolid"];
				this.type = context.Request["notetype"];
				if (!string.IsNullOrEmpty(context.Request["callbackparam"]))
				{
					context.Response.Write(this.GetNotes(context));
					return;
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(context.Request["noteid"]))
				{
					context.Response.Write(this.GetNoteInfo(context.Request["noteid"], context));
					return;
				}
				string a;
				if (!string.IsNullOrEmpty(context.Request.Form["type"]) && (a = context.Request.Form["type"]) != null)
				{
					if (a == "GetNotesByPage")
					{
						context.Response.Write(this.GetNotesByPage(context));
						return;
					}
					if (a == "detailinfo")
					{
						context.Response.Write(this.GetNoteDetail(context));
						return;
					}
					if (a == "GetNotesList")
					{
						this.GetNotesList(context);
						return;
					}
					if (a == "AddSchoolNotes")
					{
						this.AddNotes(context);
						return;
					}
					if (!(a == "GetCreator"))
					{
						return;
					}
					this.GetCreator(context);
				}
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00095BB4 File Offset: 0x00093DB4
		private string GetNoteDetail(HttpContext context)
		{
			string text = context.Request["id"];
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_SchoolNotes a left join BM_Areas b on a.SchoolColumnID=b.ColumnID", 1, "a.ID,b.AreaName ,a.NoteTitle ,a.NoteContent,convert(varchar(255),a.NoteDate,20) NoteDate,a.Creator,a.Attachment", string.Format("a.ID='{0}'", text), "ID", null).Tables[0];
				this.bllRead.ReadMessage(CodeTable.MessageType.gonggao_tongzhi, dataTable.Rows[0]["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
				return JsonConvert.SerializeObject(dataTable);
			}
			return "[]";
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00095C58 File Offset: 0x00093E58
		private string GetNotesByPage(HttpContext context)
		{
			string where = this.GetWhere(context);
			int num = 7;
			GetSchoolNotes.ListInfos listInfos = new GetSchoolNotes.ListInfos();
			int pageIndex = int.Parse(context.Request["page"]);
			int count = GetRecordByPageOrder.GetCount("JC_SchoolNotes", where, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_SchoolNotes ", num, pageIndex, "ID,NoteTitle,case WHEN NoteDate is null then '' else Convert(varchar(30),NoteDate,23) END  NoteDate,SchoolColumnID", where, "NoteDate DESC", null).Tables[0];
			dataTable.Columns.Add("IsRead", typeof(string));
			YunEdu.BLL.JC_Message jc_Message = new YunEdu.BLL.JC_Message();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (jc_Message.IsRead(new Guid(this.ac.UserId), dataRow["ID"].ToString()))
				{
					dataRow["IsRead"] = "1";
				}
				else
				{
					dataRow["IsRead"] = "0";
				}
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			listInfos.ColumnDepth = this.ColumnDepth;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00095DB4 File Offset: 0x00093FB4
		private void GetNotesList(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			GetSchoolNotes.ListInfos listInfos = new GetSchoolNotes.ListInfos();
			int num = 7;
			string s = context.Request.Form["columnId"];
			int pageIndex = int.Parse(context.Request.Form["page"]);
			YunEdu.Model.BM_Areas model = this.bllArea.GetModel(int.Parse(s));
			stringBuilder.Append("IsEnabled=1");
			if (model.ColumnDepth > 2)
			{
				stringBuilder.AppendFormat(" and ((SchoolColumnID={0} and sendtype=1) or (SchoolColumnID={1} and sendtype=2))", model.ColumnID, model.ColumnPath.Split(new char[]
				{
					'|'
				})[2]);
			}
			else
			{
				stringBuilder.Append(" and sendtype=1 and SchoolColumnID=" + model.ColumnID);
			}
			int count = GetRecordByPageOrder.GetCount("JC_SchoolNotes", stringBuilder.ToString(), null);
			DataTable dt = GetRecordByPageOrder.GetList("JC_SchoolNotes ", num, pageIndex, "ID,NoteTitle,case WHEN NoteDate is null then '' else Convert(varchar(30),NoteDate,23) END  NoteDate,SchoolColumnID", stringBuilder.ToString(), "NoteDate DESC", null).Tables[0];
			listInfos.dt = dt;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			listInfos.ColumnId = this.ColumnId;
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00095EFC File Offset: 0x000940FC
		private string GetWhere(HttpContext context)
		{
			string text = "IsEnabled=1 ";
			this.ColumnId = this.ac.modelAreaUser.ColumnID;
			this.ColumnDepth = this.ac.modelAreaUser.ColumnDepth;
			string columnPath = this.ac.modelAreaUser.ColumnPath;
			if (columnPath.Split(new char[]
			{
				'|'
			}).Length > 3)
			{
				text += string.Format("and ((SchoolColumnID={0} and sendtype=1) or (SchoolColumnID={1} and sendtype=2))", this.ColumnId, columnPath.Split(new char[]
				{
					'|'
				})[2]);
			}
			else
			{
				text = text + "and sendtype=1 and SchoolColumnID=" + this.ColumnId;
			}
			if (this.ac.RoleLevel.Contains(7.ToString()))
			{
				text += " and charindex('3',SendArea)>0";
			}
			else if (this.ac.RoleLevel.Contains(8.ToString()))
			{
				text += " and charindex('2',SendArea)>0";
			}
			else if (this.ac.modelAreaUser.ColumnDepth > 3)
			{
				text += " and charindex('1',SendArea)>0";
			}
			return text;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00096024 File Offset: 0x00094224
		private void AddNotes(HttpContext context)
		{
			string noteTitle = context.Request.Form["title"];
			string value = context.Request.Form["noteType"];
			string value2 = context.Request.Form["noteSendType"];
			bool isRemind = bool.Parse(context.Request.Form["remind"]);
			bool flag = bool.Parse(context.Request.Form["chkTeacher"]);
			bool flag2 = bool.Parse(context.Request.Form["chkStudent"]);
			bool flag3 = bool.Parse(context.Request.Form["chkParent"]);
			bool flag4 = bool.Parse(context.Request.Form["IsMsg"]);
			string noteContent = context.Request.Form["content"];
			string text = context.Request.Form["hidImgMediaId"];
			string text2 = context.Request.Form["hidImgList"];
			string creator = context.Request.Form["Creator"];
			try
			{
				List<string> list = new List<string>();
				string directory = CodeTable.GetDirectory(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.images);
				if (!string.IsNullOrEmpty(text))
				{
					foreach (string media_id in text.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string text3 = this._uploadFileApi.DownLoadFile(directory, media_id);
						if (!string.IsNullOrEmpty(text3))
						{
							list.Add(text3);
						}
					}
				}
				text2 += string.Join("|", list);
			}
			catch (Exception)
			{
				text2 = "";
			}
			YunEdu.Model.JC_SchoolNotes jc_SchoolNotes = new YunEdu.Model.JC_SchoolNotes();
			YunEdu.BLL.JC_SchoolNotes jc_SchoolNotes2 = new YunEdu.BLL.JC_SchoolNotes();
			YunEdu.BLL.JC_Message jc_Message = new YunEdu.BLL.JC_Message();
			string s = "";
			string text4 = "";
			if (flag2)
			{
				text4 += "3|";
			}
			if (flag3)
			{
				text4 += "2|";
			}
			if (flag)
			{
				text4 += "1|";
			}
			jc_SchoolNotes.ID = Guid.NewGuid();
			jc_SchoolNotes.UserID = new Guid(this.ac.UserId);
			jc_SchoolNotes.NoteContent = noteContent;
			jc_SchoolNotes.NoteTitle = noteTitle;
			jc_SchoolNotes.NoteDate = new DateTime?(DateTime.Now);
			jc_SchoolNotes.SchoolColumnID = new int?(this.ac.modelAreaUser.ColumnID);
			jc_SchoolNotes.SchoolColumnPath = this.ac.modelAreaUser.ColumnPath;
			jc_SchoolNotes.IsEnabled = true;
			jc_SchoolNotes.IsRemind = isRemind;
			jc_SchoolNotes.SendType = Convert.ToInt32(value2);
			jc_SchoolNotes.SendArea = text4;
			jc_SchoolNotes.Creator = creator;
			jc_SchoolNotes.NoteType = new int?(Convert.ToInt32(value));
			jc_SchoolNotes.TermID = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString()).ID;
			jc_SchoolNotes.SchoolYear = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString()).SchoolYear;
			if (!string.IsNullOrEmpty(text2))
			{
				jc_SchoolNotes.Attachment = text2;
			}
			if (jc_SchoolNotes2.Add(jc_SchoolNotes))
			{
				s = "{\"errorcode\":\"0\",\"errormsg\":\"保存成功！\"}";
				try
				{
					jc_Message.AddMessage(CodeTable.MessageType.gonggao_tongzhi, jc_SchoolNotes.ID.ToString(), jc_SchoolNotes.SchoolColumnID.ToString(), jc_SchoolNotes.SchoolColumnPath);
					if (jc_SchoolNotes.IsRemind && jc_SchoolNotes.IsEnabled)
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						new QyDeptApi();
						string text5 = "";
						DataTable dataTable = new YunEdu.BLL.aspnet_Modules_m().GetList("ModuleUrl like '/m/yun/m_schoolNotes_list.html%'").Tables[0];
						string url = string.Empty;
						if (dataTable.Rows.Count > 0)
						{
							string text6 = DESEncrypt.Encrypt(dataTable.Rows[0]["ModuleId"].ToString());
							url = string.Concat(new object[]
							{
								HttpContext.Current.Request.Url.Host,
								"/m/yun/m_schoolNote_detail.html?back=false&ctlId=btnDetail&MenuId=",
								text6,
								"&id=",
								jc_SchoolNotes.ID
							});
						}
						string title = (jc_SchoolNotes.NoteTitle.Length > 18) ? (jc_SchoolNotes.NoteTitle.Substring(0, 18) + "...") : jc_SchoolNotes.NoteTitle;
						if (this.ac.modelAreaUser.ColumnDepth > 3)
						{
							int num = 0;
							if (text4.Contains('1'))
							{
								List<YunEdu.Model.UserInfos> modelList = new YunEdu.BLL.UserInfos().GetModelList(string.Format("UserStatus=0 and IsDelete=0 and ColumnId={0}", jc_SchoolNotes.SchoolColumnID));
								foreach (YunEdu.Model.UserInfos userInfos in modelList)
								{
									num++;
									text5 = text5 + userInfos.UserNo + "|";
									if (num % 100 == 0 || num == modelList.Count)
									{
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews.title = title;
										qyArticlesNews.description = "学校公告";
										qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews.url = url;
										qyNewsMessage.news.articles.Add(qyArticlesNews);
										qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage);
										text5 = "";
									}
								}
							}
							if (text4.Contains('2'))
							{
								num = 0;
								List<YunEdu.Model.JC_FamilyInfos> modelList2 = new YunEdu.BLL.JC_FamilyInfos().GetModelList(string.Format("ColumnID={0}", jc_SchoolNotes.SchoolColumnID));
								foreach (YunEdu.Model.JC_FamilyInfos jc_FamilyInfos in modelList2)
								{
									num++;
									text5 = text5 + jc_FamilyInfos.UserName + "|";
									if (num % 100 == 0 || num == modelList2.Count)
									{
										QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews2.title = title;
										qyArticlesNews2.description = "学校公告";
										qyArticlesNews2.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews2.url = url;
										qyNewsMessage2.news.articles.Add(qyArticlesNews2);
										qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage2.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage2);
										text5 = "";
									}
								}
							}
							if (text4.Contains('3'))
							{
								num = 0;
								List<YunEdu.Model.JC_StudentInfos> modelList3 = new YunEdu.BLL.JC_StudentInfos().GetModelList(string.Format("ColumnId={0}", jc_SchoolNotes.SchoolColumnID));
								foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos in modelList3)
								{
									num++;
									text5 = text5 + jc_StudentInfos.UserName + "|";
									if (num % 100 == 0 || num == modelList3.Count)
									{
										QyNewsMessage qyNewsMessage3 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews3 = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews3.title = title;
										qyArticlesNews3.description = "学校公告";
										qyArticlesNews3.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews3.url = url;
										qyNewsMessage3.news.articles.Add(qyArticlesNews3);
										qyNewsMessage3.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage3.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage3);
										text5 = "";
									}
								}
							}
						}
						if (this.ac.modelAreaUser.ColumnDepth < 4 && jc_SchoolNotes.SendType == 1)
						{
							int num2 = 0;
							List<YunEdu.Model.BM_Areas> modelList4 = this.bllArea.GetModelList(string.Format("(parentid={0} and isSub=1) or (columnid={0} and isSub=0)", this.ac.modelAreaUser.ColumnID));
							foreach (YunEdu.Model.BM_Areas bm_Areas in modelList4)
							{
								num2++;
								text5 = text5 + bm_Areas.UserName + "|";
								if (num2 % 100 == 0 || num2 == modelList4.Count)
								{
									QyNewsMessage qyNewsMessage4 = new QyNewsMessage();
									QyArticlesNews qyArticlesNews4 = new QyArticlesNews();
									text5 = text5.Substring(0, text5.Length - 1);
									qyArticlesNews4.title = title;
									qyArticlesNews4.description = "教育局公告";
									qyArticlesNews4.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
									qyArticlesNews4.url = url;
									qyNewsMessage4.news.articles.Add(qyArticlesNews4);
									qyNewsMessage4.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
									qyNewsMessage4.touser = text5;
									qySendMessageApi.SendMessage(qyNewsMessage4);
									text5 = "";
								}
							}
						}
						if (this.ac.modelAreaUser.ColumnDepth == 3 && jc_SchoolNotes.SendType == 2)
						{
							int num3 = 0;
							if (text4.Contains('1'))
							{
								DataTable dataTable2 = new YunEdu.BLL.UserInfos().GetList(string.Format("IsOrg=0 and UserStatus=0 and IsDelete=0 and columnpath like '{0}|%'", this.ac.modelAreaUser.ColumnPath)).Tables[0];
								foreach (object obj in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									num3++;
									text5 = text5 + dataRow["UserNo"] + "|";
									if (num3 % 1000 == 0 || num3 == dataTable2.Rows.Count)
									{
										QyNewsMessage qyNewsMessage5 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews5 = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews5.title = title;
										qyArticlesNews5.description = "教育局公告";
										qyArticlesNews5.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews5.url = url;
										qyNewsMessage5.news.articles.Add(qyArticlesNews5);
										qyNewsMessage5.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage5.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage5);
										text5 = "";
									}
								}
							}
							if (text4.Contains('2'))
							{
								num3 = 0;
								DataTable dataTable2 = new YunEdu.BLL.JC_FamilyInfos().GetList(string.Format("columnpath like '{0}|%'", this.ac.modelAreaUser.ColumnPath)).Tables[0];
								foreach (object obj2 in dataTable2.Rows)
								{
									DataRow dataRow2 = (DataRow)obj2;
									num3++;
									text5 = text5 + dataRow2["UserName"] + "|";
									if (num3 % 100 == 0 || num3 == dataTable2.Rows.Count)
									{
										QyNewsMessage qyNewsMessage6 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews6 = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews6.title = title;
										qyArticlesNews6.description = "教育局公告";
										qyArticlesNews6.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews6.url = url;
										qyNewsMessage6.news.articles.Add(qyArticlesNews6);
										qyNewsMessage6.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage6.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage6);
										text5 = "";
									}
								}
							}
							if (text4.Contains('3'))
							{
								num3 = 0;
								DataTable dataTable2 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Format("columnpath like '{0}|%'", this.ac.modelAreaUser.ColumnPath)).Tables[0];
								foreach (object obj3 in dataTable2.Rows)
								{
									DataRow dataRow3 = (DataRow)obj3;
									num3++;
									text5 = text5 + dataRow3["UserName"] + "|";
									if (num3 % 100 == 0 || num3 == dataTable2.Rows.Count)
									{
										QyNewsMessage qyNewsMessage7 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews7 = new QyArticlesNews();
										text5 = text5.Substring(0, text5.Length - 1);
										qyArticlesNews7.title = title;
										qyArticlesNews7.description = "教育局公告";
										qyArticlesNews7.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews7.url = url;
										qyNewsMessage7.news.articles.Add(qyArticlesNews7);
										qyNewsMessage7.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage7.touser = text5;
										qySendMessageApi.SendMessage(qyNewsMessage7);
										text5 = "";
									}
								}
							}
						}
					}
					if (flag4 && sms_send.IsSmsEnable(this.ac.modelAreaUser))
					{
						DataTable dataTable3 = new DataTable();
						dataTable3.Columns.Add("UserId", typeof(Guid));
						dataTable3.Columns.Add("Name", typeof(string));
						dataTable3.Columns.Add("Phone", typeof(string));
						string content = "发布一条公告通知," + jc_SchoolNotes.NoteTitle + ":" + StringHelper.DropHTML(jc_SchoolNotes.NoteContent);
						if (text4.Contains('1'))
						{
							DataTable dataTable4 = new YunEdu.BLL.JC_TeacherDept().GetTeacherBySchoolId(jc_SchoolNotes.SchoolColumnID.Value).Tables[0];
							dataTable4.Columns["MobilePhone"].ColumnName = "Phone";
							dataTable4.Columns["TName"].ColumnName = "Name";
							dataTable3.Merge(dataTable4, true, MissingSchemaAction.Ignore);
						}
						if (text4.Contains('2'))
						{
							DataTable dataTable5 = new YunEdu.BLL.JC_FamilyInfos().GetList("ColumnID=" + jc_SchoolNotes.SchoolColumnID + " AND TelPhone !=''").Tables[0];
							dataTable5.Columns["TelPhone"].ColumnName = "Phone";
							dataTable3.Merge(dataTable5, true, MissingSchemaAction.Ignore);
						}
						if (text4.Contains('3'))
						{
							DataTable dataTable6 = new YunEdu.BLL.JC_StudentInfos().GetList("ColumnId=" + jc_SchoolNotes.SchoolColumnID + " AND TelPhone is NOT NULL AND TelPhone !=''").Tables[0];
							dataTable6.Columns["TelPhone"].ColumnName = "Phone";
							dataTable6.Columns["ID"].ColumnName = "UserId";
							dataTable6.Columns["StudentName"].ColumnName = "Name";
							dataTable3.Merge(dataTable6, true, MissingSchemaAction.Ignore);
						}
						sms_send.PrepareSend(CodeTable.PaymentModule.SchoolNotes, "公告通知", this.ac.modelAreaUser, this.ac.UserId, dataTable3, content, false);
						string key = this.ac.UserId + "sms_prepare_send";
						DataTable sendList = DataCache.Get<DataTable>(key);
						sms_send.SendMessage(sendList);
					}
					goto IL_10BB;
				}
				catch (Exception ex)
				{
					s = "{\"errorcode\":\"-1\",\"errormsg\":\"" + ex.ToString() + "\"}";
					goto IL_10BB;
				}
			}
			s = "{\"errorcode\":\"-1\",\"errormsg\":\"保存失败！\"}";
			IL_10BB:
			context.Response.Write(s);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000971D8 File Offset: 0x000953D8
		private void GetCreator(HttpContext context)
		{
			string text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.ac.UserId)) + "|";
			DataTable dataTable = new YunEdu.BLL.JC_TeacherDept().GetTeacherDepts(this.ac.UserName).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text = text + dataRow["DeptName"].ToString() + "|";
			}
			context.Response.Write(text);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0009729C File Offset: 0x0009549C
		private string GetNotes(HttpContext context)
		{
			string text = "IsEnabled=1 ";
			new StringBuilder();
			text += string.Format(" and SchoolColumnID='{0}'", this.schoolid);
			if (this.type != "0")
			{
				text = text + " and NoteType=" + this.type;
			}
			DataTable value = GetRecordByPageOrder.GetListByVW("JC_SchoolNotes", 10, "ID,NoteTitle,NoteDate", text, "NoteDate DESC ", null).Tables[0];
			string text2 = JsonConvert.SerializeObject(value);
			if (text2.Equals("[]"))
			{
				text2 = "[{\"none\": \"none\"}]";
			}
			return context.Request["callbackparam"] + "(" + text2 + ")";
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00097350 File Offset: 0x00095550
		private string GetNoteInfo(string noteId, HttpContext context)
		{
			string text = "IsEnabled=1 ";
			new StringBuilder();
			text += string.Format(" and ID='{0}'", noteId);
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_SchoolNotes", 10, "ID,NoteTitle,NoteDate,NoteContent", text, "NoteDate DESC ", null).Tables[0];
			string text2 = string.IsNullOrEmpty(context.Request["callbackparam"]) ? "dt" : context.Request["callbackparam"];
			if (text2.Equals("dt"))
			{
				return Json.DataTableToJSON(dataTable, text2);
			}
			string text3 = JsonConvert.SerializeObject(dataTable);
			if (text3.Equals("[]"))
			{
				text3 = "[{\"none\": \"none\"}]";
			}
			return text2 + "(" + text3 + ")";
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0009740E File Offset: 0x0009560E
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00097414 File Offset: 0x00095614
		public string ToJson(string strjson)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < strjson.Length; i++)
			{
				char c = strjson.ToCharArray()[i];
				char c2 = c;
				if (c2 == '"')
				{
					stringBuilder.Append("\"");
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000D4E RID: 3406
		private string schoolid = "";

		// Token: 0x04000D4F RID: 3407
		private string type = "";

		// Token: 0x04000D50 RID: 3408
		private int ColumnId;

		// Token: 0x04000D51 RID: 3409
		private int ColumnDepth = 3;

		// Token: 0x04000D52 RID: 3410
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000D53 RID: 3411
		private YunEdu.BLL.aspnet_Membership bllMembership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000D54 RID: 3412
		private YunEdu.BLL.JC_SchoolNotes blllNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x04000D55 RID: 3413
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000D56 RID: 3414
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x04000D57 RID: 3415
		private YunEdu.BLL.JC_MessageRead bllRead = new YunEdu.BLL.JC_MessageRead();

		// Token: 0x02000107 RID: 263
		private class ListInfos
		{
			// Token: 0x04000D58 RID: 3416
			public DataTable dt;

			// Token: 0x04000D59 RID: 3417
			public int totalPages;

			// Token: 0x04000D5A RID: 3418
			public int totalCount;

			// Token: 0x04000D5B RID: 3419
			public int ColumnId;

			// Token: 0x04000D5C RID: 3420
			public int ColumnDepth;
		}
	}
}
