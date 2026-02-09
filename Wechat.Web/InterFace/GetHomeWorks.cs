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
	// Token: 0x0200000B RID: 11
	public class GetHomeWorks : IHttpHandler
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00005A14 File Offset: 0x00003C14
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "getinfos"))
					{
						if (!(text == "getstuinfos"))
						{
							if (!(text == "saveinfo"))
							{
								if (!(text == "getModelinfos"))
								{
									if (text == "GetClassSubject")
									{
										context.Response.Write(this.GetClassSubject(context));
									}
								}
								else
								{
									context.Response.Write(this.GetHomeworkdsModel(context));
								}
							}
							else
							{
								context.Response.Write(this.SaveInfos(context));
							}
						}
						else
						{
							context.Response.Write(this.GetStuHomeworks(context));
						}
					}
					else
					{
						context.Response.Write(this.GetHomeworks(context));
					}
				}
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00005B18 File Offset: 0x00003D18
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
			catch (Exception ex)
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
						StringBuilder stringBuilder = new StringBuilder();
						StringBuilder stringBuilder2 = new StringBuilder();
						string tname = this.bllUserInfos.GetModelByUserId(this.modelHomeworks.UserID).TName;
						string url = context.Request.Url.Authority + "/m/yun/m_homeworks_detail.html?id=" + this.modelHomeworks.ID;
						int num = 0;
						List<string> list2 = new List<string>();
						List<YunEdu.Model.JC_StudentInfos> modelList = this.bllStudent.GetModelList(string.Format("ClassID='{0}'", this.modelHomeworks.ClassID));
						List<string> list3 = new List<string>();
						StringBuilder stringBuilder3 = new StringBuilder();
						foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos in modelList)
						{
							num++;
							stringBuilder.Append(jc_StudentInfos.StudentCode);
							stringBuilder.Append("|");
							stringBuilder3.Append("'");
							stringBuilder3.Append(jc_StudentInfos.ID);
							stringBuilder3.Append("',");
							list2.Add(jc_StudentInfos.ID.ToString());
							DataSet list4 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + jc_StudentInfos.ID + "'");
							for (int j = 0; j < list4.Tables[0].Rows.Count; j++)
							{
								stringBuilder2.Append(list4.Tables[0].Rows[j]["UserName"] + "|");
								list2.Add(list4.Tables[0].Rows[j]["UserId"].ToString());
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
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的作业, "");
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								if (stringBuilder.Length > 0)
								{
									qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
									QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
								}
								stringBuilder.Clear();
								if (stringBuilder2.Length > 0)
								{
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的作业, "");
									qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
									QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
									stringBuilder2.Clear();
								}
							}
						}
						if (context.Request["IsSendSMS"] == "1")
						{
							string text5 = stringBuilder3.ToString();
							if (text5.Length > 0)
							{
								DataSet list4 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in (" + text5.Substring(0, text5.Length - 1) + ")");
								list4.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
								string text6 = context.Request["Contens"];
								DataTable sendList = sms_send.PrepareSendTable(CodeTable.PaymentModule.Homeworks, "发送作业", this.ac.modelAreaUser, this.ac.UserId, list4.Tables[0], string.Concat(new string[]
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

		// Token: 0x06000031 RID: 49 RVA: 0x000065A4 File Offset: 0x000047A4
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

		// Token: 0x06000032 RID: 50 RVA: 0x00006604 File Offset: 0x00004804
		private string GetHomeworkdsModel(HttpContext context)
		{
			DataTable value = new DataTable();
			if (!string.IsNullOrEmpty(context.Request["id"]))
			{
				value = GetRecordByPageOrder.GetModel("JC_Homeworks left join JC_GradeInfos on JC_GradeInfos.ID = JC_Homeworks.GradeID left join JC_ClassInfos on JC_ClassInfos.ID = ClassID left join Site_Dictionary on Site_Dictionary.DictTypeId=28 and DictValue=SubjectCode", "ClassName,SubjectCode,ClassName,DictText,JC_Homeworks.Contents,FinishDate,ClassID,Pictures", "JC_Homeworks.id='" + context.Request["id"] + "'", null).Tables[0];
			}
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00006678 File Offset: 0x00004878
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

		// Token: 0x06000034 RID: 52 RVA: 0x00006740 File Offset: 0x00004940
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

		// Token: 0x06000035 RID: 53 RVA: 0x000067C8 File Offset: 0x000049C8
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
				}
			}
			listInfos.dt = dataTable;
			listInfos.title = this.strTitle;
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x0000696C File Offset: 0x00004B6C
		private string GetStuWhere(HttpContext context)
		{
			string text = "1=1 ";
			if (this.ac.modelAreaUser != null)
			{
				if (this.ac.RoleLevel.Contains(8.ToString()))
				{
					Guid empty = Guid.Empty;
					Guid.TryParse(context.Request.Form["childid"], out empty);
					YunEdu.Model.JC_StudentInfos model = this.bllstudentinfos.GetModel(empty);
					if (model != null)
					{
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							"and ClassID='",
							model.ClassID,
							"'"
						});
					}
					else
					{
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							"and ClassID='",
							Guid.Empty,
							"'"
						});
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00006B2C File Offset: 0x00004D2C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000028 RID: 40
		private YunEdu.BLL.JC_Homeworks bllHomeworks = new YunEdu.BLL.JC_Homeworks();

		// Token: 0x04000029 RID: 41
		private YunEdu.Model.JC_Homeworks modelHomeworks = new YunEdu.Model.JC_Homeworks();

		// Token: 0x0400002A RID: 42
		private YunEdu.BLL.JC_StudentInfos bllstudentinfos = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400002B RID: 43
		private YunEdu.Model.JC_StudentInfos modelstudentinfos = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x0400002C RID: 44
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400002D RID: 45
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400002E RID: 46
		private string strTitle = string.Empty;

		// Token: 0x0400002F RID: 47
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000030 RID: 48
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x04000031 RID: 49
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000032 RID: 50
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0200000C RID: 12
		private class ListInfos
		{
			// Token: 0x04000033 RID: 51
			public DataTable dt;

			// Token: 0x04000034 RID: 52
			public int totalPages;

			// Token: 0x04000035 RID: 53
			public int totalCount;

			// Token: 0x04000036 RID: 54
			public string title;
		}
	}
}
