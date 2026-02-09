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
	// Token: 0x020000EE RID: 238
	public class GetHomeWorks : IHttpHandler
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0008C244 File Offset: 0x0008A444
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getinfos")
				{
					context.Response.Write(this.GetHomeworks(context));
					return;
				}
				if (a == "getstuinfos")
				{
					context.Response.Write(this.GetStuHomeworks(context));
					return;
				}
				if (a == "saveinfo")
				{
					context.Response.Write(this.SaveInfos(context));
					return;
				}
				if (a == "getModelinfos")
				{
					context.Response.Write(this.GetHomeworkdsModel(context));
					return;
				}
				if (!(a == "GetClassSubject"))
				{
					return;
				}
				context.Response.Write(this.GetClassSubject(context));
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0008C334 File Offset: 0x0008A534
		private string SaveInfos(HttpContext context)
		{
			string text = context.Request.Form["hidImgMediaId"];
			string text2 = context.Request.Form["hidImgList"];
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
			if (context.Request["ID"] != "null" && context.Request["ID"] != "")
			{
				this.modelHomeworks = this.bllHomeworks.GetModel(new Guid(context.Request["ID"]));
				if (!string.IsNullOrEmpty(context.Request["Class"]))
				{
					YunEdu.Model.JC_ClassInfos model = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(context.Request["Class"]));
					if (model != null)
					{
						this.modelHomeworks.ClassID = model.ID;
						YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
						if (model2 != null)
						{
							this.modelHomeworks.GradeID = model2.ID;
							this.modelHomeworks.TermID = model2.TermID;
							this.modelHomeworks.SchoolColumnID = model2.SchoolColumnId;
							this.modelHomeworks.SchoolColumnPath = model2.SchoolColumnPath;
						}
					}
				}
				this.modelHomeworks.SubjectCode = context.Request["Subject"];
				this.modelHomeworks.Contents = context.Request["Contens"];
				this.modelHomeworks.FinishDate = new DateTime?(DateTime.Parse(context.Request["FinishDate"]));
				this.modelHomeworks.Pictures = text2;
				if (this.bllHomeworks.Update(this.modelHomeworks))
				{
					return "{\"resault\":\"success\"}";
				}
			}
			else
			{
				if (context.Request.Cookies["RoleLevel"] == null)
				{
					return "{\"resault\":\"您没有权限！\"}";
				}
				string[] source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
				if (!source.Contains(6.ToString()))
				{
					return "{\"resault\":\"只有教师才能添加作业！\"}";
				}
				this.modelHomeworks.ID = Guid.NewGuid();
				if (!string.IsNullOrEmpty(context.Request["Class"]))
				{
					YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(context.Request["Class"]));
					if (model3 != null)
					{
						this.modelHomeworks.ClassID = model3.ID;
						YunEdu.Model.JC_GradeInfos model4 = new YunEdu.BLL.JC_GradeInfos().GetModel(model3.GradeId);
						if (model4 != null)
						{
							this.modelHomeworks.GradeID = model4.ID;
							this.modelHomeworks.TermID = this.ac.ModelTermInfos(model4.SchoolColumnId.ToString()).ID;
							this.modelHomeworks.SchoolColumnID = model4.SchoolColumnId;
							this.modelHomeworks.SchoolColumnPath = model4.SchoolColumnPath;
							this.modelHomeworks.SchoolYear = this.ac.ModelTermInfos(model4.SchoolColumnId.ToString()).SchoolYear;
						}
					}
					this.modelHomeworks.UserID = new Guid(this.ac.UserId);
					this.modelHomeworks.SubjectCode = context.Request["Subject"];
					this.modelHomeworks.Contents = context.Request["Contens"];
					this.modelHomeworks.FinishDate = new DateTime?(Convert.ToDateTime(context.Request["FinishDate"]));
					this.modelHomeworks.Pictures = text2;
					this.modelHomeworks.NoteDate = new DateTime?(DateTime.Now);
					YunEdu.BLL.Site_Dictionary site_Dictionary = new YunEdu.BLL.Site_Dictionary();
					string text4 = site_Dictionary.GetList("DictTypeId=28 and DictValue=" + this.modelHomeworks.SubjectCode).Tables[0].Rows[0]["DictText"].ToString();
					if (this.bllHomeworks.Add(this.modelHomeworks))
					{
						new YunEdu.BLL.JC_Message().AddMessageByClass(this.modelHomeworks.ClassID, CodeTable.MessageType.zuo_ye, this.modelHomeworks.ID.ToString());
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = new StringBuilder();
						string tname = this.bllUserInfos.GetModelByUserId(this.modelHomeworks.UserID).TName;
						string url = context.Request.Url.Authority + "/m/yun/m_homeworks_detail.html?id=" + this.modelHomeworks.ID;
						int num = 0;
						List<YunEdu.Model.JC_StudentInfos> modelList = this.bllStudent.GetModelList(string.Format("ClassID='{0}'", this.modelHomeworks.ClassID));
						new List<string>();
						StringBuilder stringBuilder3 = new StringBuilder();
						foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos in modelList)
						{
							num++;
							stringBuilder.Append(jc_StudentInfos.StudentCode);
							stringBuilder.Append("|");
							stringBuilder3.Append("'");
							stringBuilder3.Append(jc_StudentInfos.ID);
							stringBuilder3.Append("',");
							DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + jc_StudentInfos.ID + "'");
							for (int j = 0; j < list2.Tables[0].Rows.Count; j++)
							{
								stringBuilder2.Append(list2.Tables[0].Rows[j]["UserName"] + "|");
							}
							if (num % 100 == 0 || num == modelList.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = text4 + "作业";
								qyArticlesNews.description = tname + "发布了" + text4 + "作业。";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/homework.jpg";
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)19, "");
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								if (stringBuilder.Length > 0)
								{
									qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
									this._messageApi.SendMessage(qyNewsMessage);
								}
								stringBuilder.Clear();
								if (stringBuilder2.Length > 0)
								{
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.课表, "");
									qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
									this._messageApi.SendMessage(qyNewsMessage);
									stringBuilder2.Clear();
								}
							}
						}
						if (context.Request["IsSendSMS"] == "1")
						{
							string text5 = stringBuilder3.ToString();
							if (text5.Length > 0)
							{
								DataSet list3 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in (" + text5.Substring(0, text5.Length - 1) + ")");
								list3.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
								string text6 = context.Request["Contens"];
								DataTable sendList = sms_send.PrepareSendTable(CodeTable.PaymentModule.Homeworks, "发送作业", this.ac.modelAreaUser, this.ac.UserId, list3.Tables[0], string.Concat(new string[]
								{
									tname,
									"发布",
									text4,
									"作业：",
									text6
								}));
								sms_send.SendMessage(sendList);
							}
						}
						return "{\"resault\":\"success\"}";
					}
				}
			}
			return "{\"resault\":\"fail\"}";
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0008CC8C File Offset: 0x0008AE8C
		private string GetClassSubject(HttpContext context)
		{
			string text = context.Request["classid"];
			DataTable value = new DataTable();
			if (!string.IsNullOrEmpty(text))
			{
				value = new YunEdu.BLL.JC_Subjects().GetSubjectByClassTeacherNo(text, this.ac.UserName).Tables[0];
			}
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0008CCE0 File Offset: 0x0008AEE0
		private string GetHomeworkdsModel(HttpContext context)
		{
			DataTable value = new DataTable();
			if (!string.IsNullOrEmpty(context.Request["id"]))
			{
				value = GetRecordByPageOrder.GetModel("JC_Homeworks left join JC_GradeInfos on JC_GradeInfos.ID = JC_Homeworks.GradeID left join JC_ClassInfos on JC_ClassInfos.ID = ClassID left join Site_Dictionary on Site_Dictionary.DictTypeId=28 and DictValue=SubjectCode", "ClassName,SubjectCode,ClassName,DictText,JC_Homeworks.Contents,FinishDate,ClassID,Pictures", "JC_Homeworks.id='" + context.Request["id"] + "'", null).Tables[0];
			}
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0008CD4C File Offset: 0x0008AF4C
		private string GetHomeworks(HttpContext context)
		{
			int pageSize = 5;
			string where = this.GetWhere(context);
			GetHomeWorks.ListInfos listInfos = new GetHomeWorks.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_Homeworks", where, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dt = GetRecordByPageOrder.GetList(string.Format(" JC_Homeworks a  join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28", new object[0]), pageSize, pageIndex, "ID,Contents,DictText,case WHEN FinishDate is null then '' else Convert(varchar(30),FinishDate,20) END FinishDate,case WHEN NoteDate is null then '' else Convert(varchar(30),NoteDate,20) END NoteDate", where, "NoteDate desc,FinishDate DESC", null).Tables[0];
			listInfos.dt = dt;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0008CE08 File Offset: 0x0008B008
		private string GetWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (this.ac.modelAreaUser != null)
			{
				text = text + "and UserID='" + this.ac.UserId + "'";
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (Contents like '%{0}%') ", context.Request["keyword"]);
			}
			return text;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0008CE80 File Offset: 0x0008B080
		private string GetStuHomeworks(HttpContext context)
		{
			int pageSize = 5;
			string stuWhere = this.GetStuWhere(context);
			GetHomeWorks.ListInfos listInfos = new GetHomeWorks.ListInfos();
			listInfos.totalCount = GetRecordByPageOrder.GetCount("JC_Homeworks", stuWhere, null);
			listInfos.totalPages = (int)Math.Ceiling((double)listInfos.totalCount / 5.0);
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request["page"]))
			{
				pageIndex = int.Parse(context.Request["page"]);
			}
			DataTable dataTable = GetRecordByPageOrder.GetList(string.Format(" JC_Homeworks a  inner join Site_Dictionary b on a.SubjectCode=b.DictValue and b.DictTypeId=28", new object[0]), pageSize, pageIndex, "a.ID,Contents,DictText,case WHEN FinishDate is null then '' else Convert(varchar(30),FinishDate,20) END FinishDate,case WHEN NoteDate is null then '' else Convert(varchar(30),NoteDate,20) END NoteDate", stuWhere, "NoteDate desc,FinishDate DESC", null).Tables[0];
			string[] source = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				source = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (source.Contains(7.ToString()))
				{
					new YunEdu.BLL.JC_MessageRead().ReadMessage(CodeTable.MessageType.zuo_ye, dataRow["ID"].ToString(), new Guid(DESEncrypt.Decrypt(context.Request["UserId"])));
				}
			}
			listInfos.dt = dataTable;
			listInfos.title = this.strTitle;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0008D030 File Offset: 0x0008B230
		private string GetStuWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (this.ac.modelAreaUser != null)
			{
				if (this.ac.RoleLevel.Contains(8.ToString()))
				{
					foreach (object obj in this.bllstudentinfos.GetListByParentsUserID(this.ac.UserId).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						text = text + "and ClassID='" + GetRecordByPageOrder.GetModelField("JC_StudentInfos", "ClassID", "ID='" + dataRow["ID"].ToString() + "'") + "'";
					}
					this.strTitle = "小孩的作业";
				}
				if (this.ac.RoleLevel.Contains(7.ToString()))
				{
					text = text + "and ClassID='" + GetRecordByPageOrder.GetModelField("JC_StudentInfos", "ClassID", "ID='" + this.ac.UserId + "'") + "'";
					this.strTitle = "我的作业";
				}
			}
			if (!string.IsNullOrEmpty(context.Request["keyword"]))
			{
				text += string.Format(" and (Contents like '%{0}%') ", context.Request["keyword"]);
			}
			return text;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0008D1C0 File Offset: 0x0008B3C0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CC4 RID: 3268
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04000CC5 RID: 3269
		private YunEdu.Model.JC_Homeworks modelHomeworks = new YunEdu.Model.JC_Homeworks();

		// Token: 0x04000CC6 RID: 3270
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CC7 RID: 3271
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04000CC8 RID: 3272
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CC9 RID: 3273
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000CCA RID: 3274
		private string strTitle = string.Empty;

		// Token: 0x04000CCB RID: 3275
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000CCC RID: 3276
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x04000CCD RID: 3277
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000CCE RID: 3278
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x020000EF RID: 239
		private class ListInfos
		{
			// Token: 0x04000CCF RID: 3279
			public DataTable dt;

			// Token: 0x04000CD0 RID: 3280
			public int totalPages;

			// Token: 0x04000CD1 RID: 3281
			public int totalCount;

			// Token: 0x04000CD2 RID: 3282
			public string title;
		}
	}
}
