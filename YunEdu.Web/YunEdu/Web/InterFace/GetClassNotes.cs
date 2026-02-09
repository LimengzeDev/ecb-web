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
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000EA RID: 234
	public class GetClassNotes : IHttpHandler
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x0008A6BC File Offset: 0x000888BC
		public void ProcessRequest(HttpContext context)
		{
			if (!string.IsNullOrEmpty(this.ac.UserId))
			{
				string text = context.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetClassNotesList")
					{
						this.GetClassNotesList(context);
						return;
					}
					if (a == "GetDetailInfo")
					{
						this.GetDetailInfo(context);
						return;
					}
					if (!(a == "AddClassNotes"))
					{
						return;
					}
					this.AddClassNotes(context);
				}
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0008A738 File Offset: 0x00088938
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

		// Token: 0x06000656 RID: 1622 RVA: 0x0008A8A8 File Offset: 0x00088AA8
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
				string userName = this.ac.UserName.Substring(0, this.ac.UserName.Length - 1);
				YunEdu.Model.JC_StudentInfos modelByUserName = this.bll_student.GetModelByUserName(userName);
				if (modelByUserName == null)
				{
					return "1=2";
				}
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", modelByUserName.ClassID);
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

		// Token: 0x06000657 RID: 1623 RVA: 0x0008AB20 File Offset: 0x00088D20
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

		// Token: 0x06000658 RID: 1624 RVA: 0x0008AC30 File Offset: 0x00088E30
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
						sms_send.SendMessage(sendList);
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
					DataTable dataTable3 = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), this.ac.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_ClassNotes_detail.html%'").Tables[0];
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
									qySendMessageApi.SendMessage(qyNewsMessage);
									stringBuilder.Clear();
								}
							}
						}
					}
					goto IL_6AB;
				}
				catch (Exception)
				{
					goto IL_6AB;
				}
			}
			s = "{\"errorcode\":\"-1\",\"errormsg\":\"保存失败！\"}";
			IL_6AB:
			context.Response.Write(s);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0008B374 File Offset: 0x00089574
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CB1 RID: 3249
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CB2 RID: 3250
		private YunEdu.BLL.JC_Subjects bllSubject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x04000CB3 RID: 3251
		private YunEdu.BLL.JC_StudentInfos bll_student = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CB4 RID: 3252
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000CB5 RID: 3253
		private YunEdu.BLL.JC_ClassNotes bll_classNotes = new YunEdu.BLL.JC_ClassNotes();

		// Token: 0x04000CB6 RID: 3254
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x020000EB RID: 235
		private class ListInfos
		{
			// Token: 0x04000CB7 RID: 3255
			public DataTable dt;

			// Token: 0x04000CB8 RID: 3256
			public int totalPages;

			// Token: 0x04000CB9 RID: 3257
			public int totalCount;

			// Token: 0x04000CBA RID: 3258
			public int ColumnId;
		}
	}
}
