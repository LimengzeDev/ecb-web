using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000007 RID: 7
	public class GetClassNotes : IHttpHandler
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public void ProcessRequest(HttpContext context)
		{
			if (!string.IsNullOrEmpty(this.ac.UserId))
			{
				string text = context.Request.Form["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetClassNotesList"))
					{
						if (!(text2 == "GetDetailInfo"))
						{
							if (text2 == "AddClassNotes")
							{
								this.AddClassNotes(context);
							}
						}
						else
						{
							this.GetDetailInfo(context);
						}
					}
					else
					{
						this.GetClassNotesList(context);
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003C38 File Offset: 0x00001E38
		private void GetClassNotesList(HttpContext context)
		{
			string where = this.GetWhere(context);
			int num = 7;
			GetClassNotes.ListInfos listInfos = new GetClassNotes.ListInfos();
			int pageIndex = int.Parse(context.Request["page"]);
			int count = GetRecordByPageOrder.GetCount("JC_ClassNotes a", where, null);
			DataTable dataTable = GetRecordByPageOrder.GetList("JC_ClassNotes a", num, pageIndex, "ID,NoteTitle,case WHEN NoteDate is null then '' else Convert(varchar(30),NoteDate,20) END  NoteDate,SchoolColumnID", where, "NoteDate DESC", null).Tables[0];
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
			listInfos.ColumnId = this.ac.modelAreaUser.ColumnID;
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003DC8 File Offset: 0x00001FC8
		private string GetWhere(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("SchoolColumnID={0}", this.ac.modelAreaUser.ColumnID);
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			if (source.Contains(7.ToString()))
			{
				YunEdu.Model.JC_StudentInfos model = this.bll_student.GetModel(new Guid(this.ac.UserId));
				if (model == null)
				{
					return "1=2";
				}
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", model.ClassID);
			}
			else if (source.Contains(8.ToString()))
			{
				Guid empty = Guid.Empty;
				Guid.TryParse(context.Request.Form["childid"], out empty);
				YunEdu.Model.JC_StudentInfos model2 = this.bll_student.GetModel(empty);
				if (model2 == null)
				{
					return "1=2";
				}
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", model2.ClassID);
			}
			else if (source.Contains(6.ToString()))
			{
				DataTable dataTable = this.bllSubject.GetTeachClass(this.ac.modelAreaUser.ColumnID, this.ac.UserName, "").Tables[0];
				if (dataTable.Rows.Count == 0)
				{
					return "1=2";
				}
				List<string> list = new List<string>();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add("'" + dataRow["ID"].ToString() + "'");
				}
				stringBuilder.AppendFormat(" and a.ClassID in ({0})", string.Join(",", list));
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				stringBuilder.AppendFormat(" and (a.NoteTitle like '%{0}%')", DataSecurity.FilteSQLStrAll(context.Request["keyword"].Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000040B4 File Offset: 0x000022B4
		private void GetDetailInfo(HttpContext context)
		{
			string s = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.Form["id"]))
			{
				DataTable dataTable = this.bll_classNotes.GetDetailInfo(Guid.Parse(context.Request.Form["id"])).Tables[0];
				if (dataTable != null)
				{
					DataColumn column = new DataColumn("TName", typeof(string));
					dataTable.Columns.Add(column);
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["TName"] = this.bll_users.GetCName((Guid)dataRow["UserId"]);
					}
					s = JsonConvert.SerializeObject(dataTable);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000041E8 File Offset: 0x000023E8
		private void AddClassNotes(HttpContext context)
		{
			Guid gradeID = Guid.Parse(context.Request.Form["gradeId"]);
			Guid classID = Guid.Parse(context.Request.Form["classId"]);
			bool flag = bool.Parse(context.Request.Form["sendSms"]);
			string noteTitle = context.Request.Form["title"];
			string noteContent = context.Request.Form["content"];
			string s = string.Empty;
			YunEdu.Model.JC_ClassNotes jc_ClassNotes = new YunEdu.Model.JC_ClassNotes();
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			jc_ClassNotes.ID = Guid.NewGuid();
			jc_ClassNotes.UserID = new Guid(this.ac.UserId);
			jc_ClassNotes.NoteContent = noteContent;
			jc_ClassNotes.NoteTitle = noteTitle;
			jc_ClassNotes.NoteDate = new DateTime?(DateTime.Now);
			jc_ClassNotes.TermID = jc_TermInfos.ID;
			jc_ClassNotes.GradeID = gradeID;
			jc_ClassNotes.ClassID = classID;
			jc_ClassNotes.SchoolColumnID = new int?(this.ac.modelAreaUser.ColumnID);
			jc_ClassNotes.SchoolColumnPath = this.ac.modelAreaUser.ColumnPath;
			jc_ClassNotes.IsSmsNote = flag;
			jc_ClassNotes.IsNoteTeacher = false;
			jc_ClassNotes.IsInnerNote = false;
			jc_ClassNotes.SchoolYear = jc_TermInfos.SchoolYear;
			if (this.bll_classNotes.Add(jc_ClassNotes))
			{
				s = "{\"errorcode\":\"0\",\"errormsg\":\"保存成功！\"}";
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				List<YunEdu.Model.JC_StudentInfos> modelList = jc_StudentInfos.GetModelList(string.Format("ClassID='{0}'", jc_ClassNotes.ClassID));
				try
				{
					if (flag && modelList.Count > 0)
					{
						DataTable dataTable = new DataTable();
						dataTable.Columns.Add("Name", typeof(string));
						dataTable.Columns.Add("UserId", typeof(string));
						dataTable.Columns.Add("Phone", typeof(string));
						dataTable.Columns.Add("Content", typeof(string));
						foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos2 in modelList)
						{
							DataTable dataTable2 = new YunEdu.BLL.JC_FamilyInfos().GetList("StudentId='" + jc_StudentInfos2.ID.ToString() + "' AND isnull(TelPhone,'')<>'' AND UserId is not null").Tables[0];
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2["Name"] = dataRow["Name"];
								dataRow2["UserId"] = dataRow["UserId"];
								dataRow2["Phone"] = dataRow["TelPhone"];
								dataRow2["Content"] = string.Concat(new object[]
								{
									"尊敬的",
									dataRow["Name"],
									"家长，您有条孩子的班级公告通知：“",
									jc_ClassNotes.NoteTitle,
									"”。内容：",
									jc_ClassNotes.NoteContent
								});
								dataTable.Rows.Add(dataRow2);
							}
						}
						sms_send.PrepareSend(CodeTable.PaymentModule.ClassNotes, "班级公告通知", this.ac.modelAreaUser, this.ac.UserId, dataTable, false, false);
						string key = this.ac.UserId + "sms_prepare_send";
						DataTable sendList = DataCache.Get<DataTable>(key);
						bool flag2 = sms_send.SendMessage(sendList);
					}
				}
				catch (Exception)
				{
				}
				try
				{
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					StringBuilder stringBuilder = new StringBuilder();
					string tname = this.bllUserInfos.GetModelByUserId(jc_ClassNotes.UserID).TName;
					DataTable dataTable3 = new YunEdu.BLL.aspnet_Modules_m().GetModule("Parents", this.ac.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_ClassNotes_detail.html%'").Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						string url = string.Concat(new string[]
						{
							context.Request.Url.Authority,
							"/m/yun/m_ClassNotes_detail.html?t=",
							dataTable3.Rows[0]["ParentModuleId"].ToString(),
							"&MenuId=",
							DESEncrypt.Encrypt(dataTable3.Rows[0]["ModuleId"].ToString()),
							"&category=yun&ctlId=btnDetail&id=",
							jc_ClassNotes.ID.ToString()
						});
						int num = 0;
						foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos3 in modelList)
						{
							num++;
							DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + jc_StudentInfos3.ID + "'");
							for (int i = 0; i < list.Tables[0].Rows.Count; i++)
							{
								stringBuilder.Append(list.Tables[0].Rows[i]["UserName"] + "|");
							}
							if (num % 100 == 0 || num == modelList.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								if (stringBuilder.Length > 0)
								{
									qyArticlesNews.title = "班级公告通知";
									qyArticlesNews.description = tname + "发布新的班级公告：" + jc_ClassNotes.NoteTitle;
									qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/schoolnote.jpg";
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
									qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
									QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
									stringBuilder.Clear();
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
			}
			else
			{
				s = "{\"errorcode\":\"-1\",\"errormsg\":\"保存失败！\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000049B4 File Offset: 0x00002BB4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000015 RID: 21
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000016 RID: 22
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000017 RID: 23
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000019 RID: 25
		private YunEdu.BLL.JC_ClassNotes bll_classNotes = new YunEdu.BLL.JC_ClassNotes();

		// Token: 0x0400001A RID: 26
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x02000008 RID: 8
		private class ListInfos
		{
			// Token: 0x0400001B RID: 27
			public DataTable dt;

			// Token: 0x0400001C RID: 28
			public int totalPages;

			// Token: 0x0400001D RID: 29
			public int totalCount;

			// Token: 0x0400001E RID: 30
			public int ColumnId;
		}
	}
}
